using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

/// <summary>
/// QQ 机器人开放平台的薄封装。
/// 凭证：POST bots.qq.com/app/getAppAccessToken（appId + clientSecret），
/// 调用：Authorization: QQBot {access_token}。
/// </summary>
public class QqApi
{
    public const string ApiBase = "https://api.bot.qq.com";
    private const string TokenUrl = "https://bots.qq.com/app/getAppAccessToken";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    private readonly Func<(string appId, string secret)> _cred;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private readonly ConcurrentDictionary<string, long> _lastSend = new();

    private string _token = "";
    private long _expireAt;

    public QqApi(Func<(string appId, string secret)> cred) => _cred = cred;

    public class QqException : Exception
    {
        public int Code { get; }
        public QqException(string message, int code = 0) : base(message) => Code = code;
    }

    public string CachedToken => _token;

    // ---------- 凭证 ----------

    public async Task<string> TokenAsync(bool force = false)
    {
        if (!force && _token.Length > 0 && DateTimeOffset.Now.ToUnixTimeMilliseconds() < _expireAt) return _token;
        await _tokenLock.WaitAsync();
        try
        {
            if (!force && _token.Length > 0 && DateTimeOffset.Now.ToUnixTimeMilliseconds() < _expireAt) return _token;
            var (appId, secret) = _cred();
            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(secret))
                throw new QqException("还没填 AppID / AppSecret");

            using var req = new HttpRequestMessage(HttpMethod.Post, TokenUrl);
            req.Content = new StringContent(
                JsonConvert.SerializeObject(new { appId, clientSecret = secret }),
                Encoding.UTF8, "application/json");
            using var res = await Http.SendAsync(req);
            var text = await res.Content.ReadAsStringAsync();
            JObject obj;
            try { obj = JObject.Parse(text); }
            catch { throw new QqException($"取 access_token 返回非 JSON：{Cut(text)}"); }

            var token = obj["access_token"]?.Value<string>() ?? "";
            if (token.Length == 0)
                throw new QqException($"取 access_token 失败：code={obj["code"]} {obj["message"]}", obj["code"]?.Value<int>() ?? 0);

            var ttl = obj["expires_in"]?.Value<int>() ?? 7200;
            _token = token;
            _expireAt = DateTimeOffset.Now.ToUnixTimeMilliseconds() + Math.Max(60, ttl - 120) * 1000L;
            return _token;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    public void InvalidateToken() => _expireAt = 0;

    private static string Cut(string s) => s.Length <= 200 ? s : s[..200];

    // ---------- 通用调用 ----------

    public async Task<JObject> CallAsync(HttpMethod method, string path, object? body = null, bool retried = false)
    {
        var token = await TokenAsync(retried);
        using var req = new HttpRequestMessage(method, ApiBase + path);
        req.Headers.Authorization = new AuthenticationHeaderValue("QQBot", token);
        if (body != null)
            req.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

        using var res = await Http.SendAsync(req);
        var text = await res.Content.ReadAsStringAsync();

        // 401 / 凭证过期：刷一次 token 再试
        if ((res.StatusCode == System.Net.HttpStatusCode.Unauthorized || res.StatusCode == System.Net.HttpStatusCode.Forbidden) && !retried)
        {
            InvalidateToken();
            await Task.Delay(300);
            return await CallAsync(method, path, body, true);
        }

        JObject obj;
        try { obj = string.IsNullOrWhiteSpace(text) ? new JObject() : JObject.Parse(text); }
        catch { throw new QqException($"QQ {path} 返回非 JSON：{Cut(text)}"); }

        var code = obj["code"]?.Value<int>() ?? 0;
        if (code != 0)
        {
            // 凭证类错误，换新 token 再试一次
            if (!retried && (code == 11241 || code == 11242 || code == 11243 || code == 11244 || code == 11245))
            {
                InvalidateToken();
                await Task.Delay(300);
                return await CallAsync(method, path, body, true);
            }
            throw new QqException($"QQ {path} 失败 code={code} {obj["message"]}", code);
        }
        if (!res.IsSuccessStatusCode && obj.Count == 0)
            throw new QqException($"QQ {path} HTTP {(int)res.StatusCode}");
        return obj;
    }

    // ---------- 具体接口 ----------

    public Task<JObject> MeAsync() => CallAsync(HttpMethod.Get, "/users/@me");

    public async Task<string> GatewayUrlAsync()
    {
        var data = await CallAsync(HttpMethod.Get, "/gateway");
        return data["url"]?.Value<string>() ?? "";
    }

    /// <summary>群消息：带 msgId 是被动回复，不带就是主动推送（要权限、每月限量）</summary>
    public Task<JObject> SendGroupAsync(string groupOpenId, string content, string? msgId = null, int msgSeq = 1, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(groupOpenId)) throw new QqException("群 openid 为空，没法发消息");
        return SendAsync($"/v2/groups/{Uri.EscapeDataString(groupOpenId)}/messages", "g:" + groupOpenId, content, msgId, msgSeq, imageUrl);
    }

    public Task<JObject> SendC2CAsync(string userOpenId, string content, string? msgId = null, int msgSeq = 1, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(userOpenId)) throw new QqException("用户 openid 为空，没法发私聊");
        return SendAsync($"/v2/users/{Uri.EscapeDataString(userOpenId)}/messages", "u:" + userOpenId, content, msgId, msgSeq, imageUrl);
    }

    public Task<JObject> SendChannelAsync(string channelId, string content, string? msgId = null, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(channelId)) throw new QqException("频道 ID 为空，没法发消息");
        return SendAsync($"/channels/{Uri.EscapeDataString(channelId)}/messages", "c:" + channelId, content, msgId, 1, imageUrl);
    }

    private async Task<JObject> SendAsync(string path, string rateKey, string content, string? msgId, int msgSeq, string? imageUrl)
    {
        // 同一个目标每秒最多 5 条，简单错开一下
        var now = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        if (_lastSend.TryGetValue(rateKey, out var last) && now - last < 250)
            await Task.Delay((int)(250 - (now - last)));
        _lastSend[rateKey] = DateTimeOffset.Now.ToUnixTimeMilliseconds();

        var body = new Dictionary<string, object>
        {
            ["content"] = content ?? "",
            ["msg_type"] = 0
        };
        if (!string.IsNullOrWhiteSpace(msgId))
        {
            body["msg_id"] = msgId;
            body["msg_seq"] = msgSeq;
        }
        if (!string.IsNullOrWhiteSpace(imageUrl))
        {
            body["content"] = "";
            body["image"] = imageUrl;
            body["msg_type"] = 1;
        }
        return await CallAsync(HttpMethod.Post, path, body);
    }

    public Task<JObject> GroupInfoAsync(string groupOpenId) =>
        CallAsync(HttpMethod.Get, $"/v2/groups/{Uri.EscapeDataString(groupOpenId)}/info");

    public Task<JObject> GuildsAsync() => CallAsync(HttpMethod.Get, "/users/@me/guilds");

    public Task<JObject> GuildChannelsAsync(string guildId) =>
        CallAsync(HttpMethod.Get, $"/guilds/{Uri.EscapeDataString(guildId)}/channels");

    public Task<JObject> DeleteGroupMessageAsync(string groupOpenId, string messageId) =>
        CallAsync(HttpMethod.Delete, $"/v2/groups/{Uri.EscapeDataString(groupOpenId)}/messages/{Uri.EscapeDataString(messageId)}");
}

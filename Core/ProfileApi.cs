using System.Collections.Concurrent;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

/// <summary>
/// 通行证（authlib-injector / bless skin 那套 Yggdrasil）查询：
/// ApiRoot 是完整的根地址，形如 https://auth.mc-user.com:233/&lt;站点ID&gt;，
/// 只能往后拼路径，绝不能截掉最后那段站点 ID。
/// </summary>
public static class ProfileApi
{
    private record CacheEntry(string Value, long At);
    private static readonly ConcurrentDictionary<string, CacheEntry> LookupCache = new();
    private static readonly ConcurrentDictionary<string, CacheEntry> SkinCache = new();
    private const long TtlMs = 10 * 60 * 1000;

    private static HttpClient Client()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "MSLX-KajiuliQqBot/1.7");
        http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
        return http;
    }

    /// <summary>名字 → uuid；missing=true 表示这个名字在通行证里不存在（没注册）</summary>
    public static async Task<(bool missing, string id)> LookupAsync(string apiRoot, string name, Action<string>? log = null)
    {
        var root = (apiRoot ?? "").Trim().TrimEnd('/');
        if (root.Length == 0 || string.IsNullOrWhiteSpace(name)) return (false, "");

        var key = "n:" + name.ToLowerInvariant();
        if (LookupCache.TryGetValue(key, out var hit) && DateTimeOffset.Now.ToUnixTimeMilliseconds() - hit.At < TtlMs)
            return (hit.Value == "", hit.Value);

        using var http = Client();

        // 标准写法：POST {root}/api/profiles/minecraft，body 是名字数组
        try
        {
            using var body = new StringContent(JsonConvert.SerializeObject(new[] { name }), Encoding.UTF8, "application/json");
            using var res = await http.PostAsync($"{root}/api/profiles/minecraft", body);
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                LookupCache[key] = new CacheEntry("", Now());
                return (true, "");
            }
            if (res.IsSuccessStatusCode)
            {
                var arr = JToken.Parse(await res.Content.ReadAsStringAsync()) as JArray;
                if (arr == null || arr.Count == 0)
                {
                    LookupCache[key] = new CacheEntry("", Now());
                    return (true, "");
                }
                var id = arr[0]?["id"]?.Value<string>() ?? "";
                LookupCache[key] = new CacheEntry(id, Now());
                return (false, id);
            }
            log?.Invoke($"通行证 POST 查询返回 {(int)res.StatusCode}，改用 GET 再试");
        }
        catch (Exception ex)
        {
            log?.Invoke($"通行证 POST 查询失败：{ex.Message}");
        }

        // 有些实现只支持 GET {root}/api/profiles/minecraft/<name>
        try
        {
            using var res = await http.GetAsync($"{root}/api/profiles/minecraft/{Uri.EscapeDataString(name)}");
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                LookupCache[key] = new CacheEntry("", Now());
                return (true, "");
            }
            if (!res.IsSuccessStatusCode) return (false, "");
            var json = JToken.Parse(await res.Content.ReadAsStringAsync());
            if (json is JArray arr && arr.Count == 0)
            {
                LookupCache[key] = new CacheEntry("", Now());
                return (true, "");
            }
            var id = json is JArray a ? a[0]?["id"]?.Value<string>() ?? "" : json["id"]?.Value<string>() ?? "";
            LookupCache[key] = new CacheEntry(id, Now());
            return (false, id);
        }
        catch (Exception ex)
        {
            log?.Invoke($"通行证 GET 查询失败：{ex.Message}");
            return (false, "");
        }
    }

    /// <summary>uuid → 皮肤贴图地址（拿不到就返回空串）</summary>
    public static async Task<string> SkinUrlAsync(string apiRoot, string uuid, Action<string>? log = null)
    {
        var root = (apiRoot ?? "").Trim().TrimEnd('/');
        var id = (uuid ?? "").Trim().Replace("-", "");
        if (root.Length == 0 || id.Length == 0) return "";

        var key = "s:" + id.ToLowerInvariant();
        if (SkinCache.TryGetValue(key, out var hit) && DateTimeOffset.Now.ToUnixTimeMilliseconds() - hit.At < TtlMs)
            return hit.Value == "-" ? "" : hit.Value;

        try
        {
            using var http = Client();
            using var res = await http.GetAsync($"{root}/sessionserver/session/minecraft/profile/{id}?unsigned=true");
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                SkinCache[key] = new CacheEntry("-", Now());
                return "";
            }
            if (!res.IsSuccessStatusCode)
            {
                log?.Invoke($"皮肤查询返回 {(int)res.StatusCode}");
                return "";
            }

            var json = JToken.Parse(await res.Content.ReadAsStringAsync());
            var props = json["properties"] as JArray ?? new JArray();
            foreach (var p in props)
            {
                if (!string.Equals(p?["name"]?.Value<string>(), "textures", StringComparison.OrdinalIgnoreCase)) continue;
                var b64 = p?["value"]?.Value<string>() ?? "";
                if (b64.Length == 0) continue;
                var raw = Encoding.UTF8.GetString(Convert.FromBase64String(b64));
                var tex = JToken.Parse(raw);
                var url = tex["textures"]?["SKIN"]?["url"]?.Value<string>() ?? "";
                if (url.Length > 0)
                {
                    SkinCache[key] = new CacheEntry(url, Now());
                    return url;
                }
            }

            SkinCache[key] = new CacheEntry("-", Now());
            return "";
        }
        catch (Exception ex)
        {
            log?.Invoke($"皮肤查询失败：{ex.Message}");
            return "";
        }
    }

    private static long Now() => DateTimeOffset.Now.ToUnixTimeMilliseconds();
}

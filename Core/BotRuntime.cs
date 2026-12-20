using System.Collections.Concurrent;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

public class LogLine
{
    public long Seq { get; set; }
    public string Clock { get; set; } = "";
    public string Level { get; set; } = "info";
    public string Message { get; set; } = "";
    public long Time { get; set; }
}

/// <summary>某台实例的运行态（不落盘）</summary>
public class ServerRuntime
{
    public int InstanceId { get; set; }
    public string Name { get; set; } = "";
    public bool Running { get; set; }
    public HashSet<string> Players { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int PlayerCount => Players.Count;
    public long LastSeen { get; set; }
    public long DownAt { get; set; }
    public bool CloseNotified { get; set; }
    public bool OfflineNotified { get; set; }
    public bool OnlineNotified { get; set; }
    public CancellationTokenSource? CloseTimer { get; set; }
    public CancellationTokenSource? OfflineTimer { get; set; }
}

/// <summary>一条消息从哪来、该回哪去</summary>
public class MsgContext
{
    /// <summary>group 群聊 / c2c 单聊 / guild 频道</summary>
    public string Kind { get; set; } = "";
    /// <summary>群 openid 或用户 openid</summary>
    public string TargetId { get; set; } = "";
    public string ChannelId { get; set; } = "";
    public string GuildId { get; set; } = "";
    /// <summary>用户对当前机器人的 openid</summary>
    public string UserOpenId { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string MsgId { get; set; } = "";
    public bool IsDm => Kind == "c2c";

    public string Where => Kind switch
    {
        "group" => "群聊",
        "c2c" => "单聊",
        _ => "频道"
    };
}

/// <summary>待验证的绑定：玩家必须用这个游戏角色在服里发一次验证码，才认这个 QQ</summary>
public class PendingBind
{
    public string OpenId { get; set; } = "";
    public string QqName { get; set; } = "";
    public string Mc { get; set; } = "";
    public string McUuid { get; set; } = "";
    public string Code { get; set; } = "";
    public string Kind { get; set; } = "";
    public string TargetId { get; set; } = "";
    public string ChannelId { get; set; } = "";
    public long ExpireAt { get; set; }
}

public class RecentTarget
{
    public string Kind { get; set; } = "";
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public long At { get; set; }
    public int Hits { get; set; }
}

/// <summary>
/// 插件运行态的集合点：配置、绑定、日志、QQ 连接、各实例状态都从这里拿。
/// </summary>
public class BotRuntime
{
    private const int MaxLogLines = 600;

    public string DataDir { get; }
    public SettingsStore Settings { get; }
    public BindStore Bindings { get; }
    public QqApi Api { get; }
    public QqGateway Gateway { get; private set; } = null!;

    public ConcurrentDictionary<int, ServerRuntime> Servers { get; } = new();
    public ConcurrentDictionary<string, RecentTarget> Recent { get; } = new();
    /// <summary>玩家名（小写）→ 待验证的绑定</summary>
    public ConcurrentDictionary<string, PendingBind> PendingBinds { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Stats Counters { get; } = new();

    private readonly List<LogLine> _logs = new();
    private readonly object _logLock = new();
    private long _logSeq;

    /// <summary>同一条消息（msg_id）最多回 5 条，记一下发到第几条</summary>
    private readonly ConcurrentDictionary<string, int> _msgSeq = new();
    /// <summary>主动消息发失败（没权限）后先安静 10 分钟</summary>
    private long _activeBrokenAt;

    public BotRuntime(string dataDir, MSLX.SDK.Interfaces.IPluginConfigBridge? bridge = null)
    {
        DataDir = dataDir;
        Directory.CreateDirectory(dataDir);
        Settings = new SettingsStore(dataDir, bridge);
        Bindings = new BindStore(dataDir);
        Api = new QqApi(() => (Settings.Current.Qq.AppId, Settings.Current.Qq.AppSecret));
    }

    public class Stats
    {
        public int MsgsIn;
        public int MsgsOut;
        public int Cmds;
        public int CmdFail;
        public long StartedAt = DateTimeOffset.Now.ToUnixTimeMilliseconds();
    }

    public void InitGateway(Func<string, JObject, Task> onDispatch)
    {
        Gateway = new QqGateway(Api, onDispatch, (status, extra) =>
        {
            if (status == "online") Log("info", "QQ 机器人已连接");
            if (status == "error") Log("warn", $"QQ 连接异常：{extra}");
        }, Settings.Current.Qq.Intents);
    }

    // ---------- 日志 ----------

    public void Log(string level, string message)
    {
        var line = new LogLine
        {
            Seq = Interlocked.Increment(ref _logSeq),
            Clock = DateTime.Now.ToString("HH:mm:ss"),
            Level = level,
            Message = message,
            Time = DateTimeOffset.Now.ToUnixTimeMilliseconds()
        };
        lock (_logLock)
        {
            _logs.Add(line);
            if (_logs.Count > MaxLogLines) _logs.RemoveRange(0, _logs.Count - MaxLogLines);
        }
        switch (level)
        {
            case "error": SDK.MSLX.Logger.Error(message, null!); break;
            case "warn": SDK.MSLX.Logger.Warn(message); break;
            case "debug": SDK.MSLX.Logger.Debug(message); break;
            default: SDK.MSLX.Logger.Info(message); break;
        }
    }

    public List<LogLine> Tail(int count = 200, long afterSeq = 0)
    {
        lock (_logLock)
        {
            if (afterSeq > 0) return _logs.Where(l => l.Seq > afterSeq).ToList();
            return _logs.Skip(Math.Max(0, _logs.Count - count)).ToList();
        }
    }

    // ---------- 会话记录 ----------

    public void TouchTarget(string kind, string id, string name = "")
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        var key = kind + ":" + id;
        Recent.AddOrUpdate(key,
            _ => new RecentTarget { Kind = kind, Id = id, Name = name, At = DateTimeOffset.Now.ToUnixTimeMilliseconds(), Hits = 1 },
            (_, old) =>
            {
                old.At = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                old.Hits++;
                if (!string.IsNullOrWhiteSpace(name)) old.Name = name;
                return old;
            });
    }

    public List<RecentTarget> RecentTargets() =>
        Recent.Values.OrderByDescending(t => t.At).Take(30).ToList();

    // ---------- 绑定身份校验 ----------

    /// <summary>发起绑定：先给一个 6 位验证码，玩家得用这个角色在游戏里发一遍</summary>
    public PendingBind CreatePendingBind(MsgContext ctx, string mc, string mcUuid = "")
    {
        var code = Random.Shared.Next(100000, 999999).ToString();
        var p = new PendingBind
        {
            OpenId = ctx.UserOpenId,
            QqName = ctx.DisplayName,
            Mc = mc,
            McUuid = mcUuid ?? "",
            Code = code,
            Kind = ctx.Kind,
            TargetId = ctx.TargetId,
            ChannelId = ctx.ChannelId,
            ExpireAt = DateTimeOffset.Now.ToUnixTimeMilliseconds() + 10 * 60 * 1000
        };
        PendingBinds[mc.ToLowerInvariant()] = p;
        Log("info", $"发起绑定校验：{ctx.DisplayName} ↔ {mc}，验证码 {code}（10 分钟内有效）");
        return p;
    }

    /// <summary>游戏聊天里出现验证码 → 认定是本人，完成绑定</summary>
    public PendingBind? ConfirmBind(string player, string text)
    {
        if (string.IsNullOrWhiteSpace(player) || string.IsNullOrWhiteSpace(text)) return null;
        if (!PendingBinds.TryGetValue(player.ToLowerInvariant(), out var p)) return null;
        if (p.ExpireAt < DateTimeOffset.Now.ToUnixTimeMilliseconds())
        {
            PendingBinds.TryRemove(player.ToLowerInvariant(), out _);
            _ = SendToPendingTargetAsync(p, $"⚠️ {p.Mc} 的绑定验证码过期了，重新发一次「绑定 {p.Mc}」拿新码。");
            return null;
        }
        if (!System.Text.RegularExpressions.Regex.IsMatch(text, $@"(?<!\d){p.Code}(?!\d)")) return null;
        PendingBinds.TryRemove(player.ToLowerInvariant(), out _);
        Bindings.Bind(p.OpenId, p.QqName, p.Mc, p.McUuid);
        Log("info", $"绑定校验通过：{p.QqName} ↔ {p.Mc}");
        return p;
    }

    /// <summary>往当初发起绑定的那个群 / 频道回一条</summary>
    public async Task SendToPendingTargetAsync(PendingBind p, string text)
    {
        var body = Plain(text);
        if (string.IsNullOrWhiteSpace(body)) return;
        try
        {
            if (p.Kind == "guild" && !string.IsNullOrWhiteSpace(p.ChannelId)) await Api.SendChannelAsync(p.ChannelId, body);
            else if (p.Kind == "group" && !string.IsNullOrWhiteSpace(p.TargetId)) await Api.SendGroupAsync(p.TargetId, body);
            else if (!string.IsNullOrWhiteSpace(p.TargetId)) await Api.SendC2CAsync(p.TargetId, body);
            Counters.MsgsOut++;
        }
        catch (Exception ex)
        {
            Log("warn", $"绑定回执发送失败：{ex.Message}");
        }
    }

    // ---------- 发送 ----------

    /// <summary>QQ 消息是纯文本，把 markdown 的星号去掉，别让玩家看到 **名字**</summary>
    public static string Plain(string text) =>
        string.IsNullOrEmpty(text) ? "" : text.Replace("**", "").Replace("__", "");

    private static List<string> Split(string text, int max = 900)
    {
        var list = new List<string>();
        var body = text ?? "";
        while (body.Length > max)
        {
            var cut = body.LastIndexOf('\n', max - 1);
            if (cut < max / 2) cut = max;
            list.Add(body[..cut]);
            body = body[cut..].TrimStart('\n');
        }
        if (body.Length > 0) list.Add(body);
        return list;
    }

    /// <summary>回一条消息：能被动回复就带上 msg_id（不占主动消息额度）</summary>
    public async Task ReplyAsync(MsgContext ctx, string text)
    {
        text = Plain(text);
        if (string.IsNullOrWhiteSpace(text)) return;
        foreach (var seg in Split(text))
        {
            if (ctx.Kind == "guild")
            {
                await Api.SendChannelAsync(ctx.ChannelId, seg, ctx.MsgId);
            }
            else
            {
                var seq = 1;
                if (!string.IsNullOrWhiteSpace(ctx.MsgId))
                    seq = _msgSeq.AddOrUpdate(ctx.MsgId, 1, (_, v) => v + 1);
                if (seq > 5)
                {
                    Log("warn", $"同一条消息已回复 5 次，后面这条发不出去：{Short(seg)}");
                    return;
                }
                if (ctx.Kind == "group") await Api.SendGroupAsync(ctx.TargetId, seg, ctx.MsgId, seq);
                else await Api.SendC2CAsync(ctx.TargetId, seg, ctx.MsgId, seq);
            }
            Counters.MsgsOut++;
        }
    }

    private static string Short(string s) => s.Length <= 40 ? s : s[..40];

    /// <summary>播报：发到服务器配的群和频道，没有 msg_id，属主动消息</summary>
    public async Task NotifyAsync(ServerSection srv, string text)
    {
        text = Plain(text);
        if (string.IsNullOrWhiteSpace(srv.GroupOpenId) && string.IsNullOrWhiteSpace(srv.ChannelId)) return;
        if (DateTimeOffset.Now.ToUnixTimeMilliseconds() - _activeBrokenAt < 10 * 60 * 1000)
        {
            Log("debug", $"播报「{srv.Name}」跳过（主动消息暂时发不出去）：{Short(text)}");
            return;
        }

        var body = $"[{DateTime.Now:HH:mm}] {text}";
        var sent = false;
        if (!string.IsNullOrWhiteSpace(srv.ChannelId))
        {
            try
            {
                await Api.SendChannelAsync(srv.ChannelId, body);
                sent = true;
            }
            catch (Exception ex)
            {
                Log("warn", $"频道播报失败：{ex.Message}");
            }
        }
        if (!string.IsNullOrWhiteSpace(srv.GroupOpenId))
        {
            try
            {
                await Api.SendGroupAsync(srv.GroupOpenId, body);
                sent = true;
            }
            catch (Exception ex)
            {
                _activeBrokenAt = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                Log("warn", $"群播报失败：{ex.Message}。群主动消息每月只有 4 条额度，开通了「主动消息」权限才稳定；想长期播报建议填一个频道 ID");
            }
        }
        if (!sent) Log("warn", $"播报「{srv.Name}」没发出去：{Short(text)}");
    }

    public ServerRuntime RuntimeOf(int instanceId, string name = "")
    {
        return Servers.GetOrAdd(instanceId, id => new ServerRuntime { InstanceId = id, Name = name });
    }

    public void ResetCounters()
    {
        Counters.MsgsIn = 0;
        Counters.MsgsOut = 0;
        Counters.Cmds = 0;
        Counters.CmdFail = 0;
    }
}

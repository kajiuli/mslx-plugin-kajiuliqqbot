using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

/// <summary>
/// QQ 事件入口：群 @、单聊、频道 @、频道私信，以及被拉群/加好友这类系统事件。
/// </summary>
public class MessageRouter
{
    private readonly BotRuntime _rt;
    private readonly ServerHub _hub;
    private readonly Commands _cmds;

    private readonly Dictionary<string, long> _seenMsg = new();
    private readonly object _lock = new();

    private static readonly Regex MentionRx = new(@"<@!?[0-9A-Za-z\-_]+>", RegexOptions.Compiled);
    private static readonly Regex PrefixRx = new(@"^[/!！／]\s*", RegexOptions.Compiled);

    private static readonly HashSet<string> SyncHeads = new(StringComparer.OrdinalIgnoreCase) { "同步码", "sync", "同步" };
    private static readonly HashSet<string> SelfHeads = new(StringComparer.OrdinalIgnoreCase) { "我是谁", "whoami", "帮助", "help", "?", "状态", "status", "绑定", "bind", "解绑", "unbind" };

    public MessageRouter(BotRuntime rt, ServerHub hub)
    {
        _rt = rt;
        _hub = hub;
        _cmds = new Commands(rt, hub, (ctx, text) => _rt.ReplyAsync(ctx, text));
    }

    public Commands Commands => _cmds;

    // ---------- 去重 ----------

    private bool FirstTime(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return true;
        var now = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        lock (_lock)
        {
            foreach (var k in _seenMsg.Where(kv => now - kv.Value > 30 * 60 * 1000).Select(kv => kv.Key).ToList())
                _seenMsg.Remove(k);
            if (_seenMsg.ContainsKey(key)) return false;
            _seenMsg[key] = now;
            return true;
        }
    }

    // ---------- 入口 ----------

    public async Task OnDispatchAsync(string t, JObject d)
    {
        switch (t)
        {
            case "GROUP_AT_MESSAGE_CREATE":
            case "GROUP_MESSAGE_CREATE":
                await HandleAsync("group", d);
                break;
            case "C2C_MESSAGE_CREATE":
                await HandleAsync("c2c", d);
                break;
            case "AT_MESSAGE_CREATE":
            case "DIRECT_MESSAGE_CREATE":
                await HandleAsync("guild", d);
                break;
            case "GROUP_ADD_ROBOT":
            {
                var gid = d["group_openid"]?.Value<string>() ?? d["openid"]?.Value<string>() ?? "";
                _rt.TouchTarget("group", gid);
                _rt.Log("info", $"机器人被拉进群：{gid}（在群里发「绑定群 <服名>」就能接上）");
                _ = NameGroupAsync(gid);
                break;
            }
            case "GROUP_DEL_ROBOT":
                _rt.Log("info", $"机器人被移出群：{d["group_openid"]?.Value<string>()}");
                break;
            case "FRIEND_ADD":
                _rt.Log("info", $"有人加了机器人好友：{d["openid"]?.Value<string>()}");
                break;
            case "FRIEND_DEL":
                _rt.Log("info", $"有人删了机器人好友：{d["openid"]?.Value<string>()}");
                break;
            case "GROUP_BOT_RECV_SCOPE_CHANGE":
                _rt.Log("info", "群消息接收范围变了（可能开了/关了自由回复）");
                break;
            default:
                // 其他事件（如 C2C_MSG_RECEIVE、GROUP_MSG_RECEIVE 等）先记下来，方便排查收不到消息的原因
                _rt.Log("debug", $"未处理事件：{t}");
                break;
        }
    }

    private async Task NameGroupAsync(string groupOpenId)
    {
        try
        {
            var info = await _rt.Api.GroupInfoAsync(groupOpenId);
            var name = info["group_name"]?.Value<string>() ?? info["name"]?.Value<string>() ?? "";
            if (name.Length > 0) _rt.TouchTarget("group", groupOpenId, name);
        }
        catch { }
    }

    private async Task HandleAsync(string kind, JObject d)
    {
        var author = d["author"] as JObject;
        var msgId = d["id"]?.Value<string>() ?? "";
        if (!FirstTime(kind + ":" + msgId)) return;

        var raw = d["content"]?.Value<string>() ?? "";
        var text = MentionRx.Replace(raw, " ").Trim();
        text = Regex.Replace(text, @"\s{2,}", " ");
        if (text.Length == 0) text = "";

        string targetId, userOpenId, displayName, channelId = "", guildId = "";
        if (kind == "group")
        {
            targetId = d["group_openid"]?.Value<string>() ?? "";
            userOpenId = author?["member_openid"]?.Value<string>() ?? author?["id"]?.Value<string>() ?? "";
            displayName = "群友" + Tail(userOpenId, 4);
            _rt.TouchTarget("group", targetId);
        }
        else if (kind == "c2c")
        {
            targetId = author?["user_openid"]?.Value<string>() ?? author?["id"]?.Value<string>() ?? "";
            userOpenId = targetId;
            displayName = "QQ" + Tail(userOpenId, 4);
            _rt.TouchTarget("c2c", targetId);
        }
        else
        {
            channelId = d["channel_id"]?.Value<string>() ?? "";
            guildId = d["guild_id"]?.Value<string>() ?? "";
            targetId = channelId;
            userOpenId = author?["id"]?.Value<string>() ?? "";
            displayName = author?["username"]?.Value<string>() ?? ("频道用户" + Tail(userOpenId, 4));
            _rt.TouchTarget("guild", channelId, guildId);
        }

        var ctx = new MsgContext
        {
            Kind = kind,
            TargetId = targetId,
            ChannelId = channelId,
            GuildId = guildId,
            UserOpenId = userOpenId,
            DisplayName = displayName,
            MsgId = msgId
        };

        var cfg = _rt.Settings.Current;
        var bound = kind == "c2c" ? null : cfg.ServerOfTarget(kind == "group" ? targetId : null, channelId);

        _rt.Log("info", $"收到{KindName(kind)}消息：{displayName}「{text}」{(bound == null ? "（这里还没绑定服务器）" : $"（绑定：{_cmds.NameOf(bound)}）")}");

        if (text.Length == 0)
        {
            if (kind == "c2c") await _rt.ReplyAsync(ctx, CmdText.Help);
            return;
        }

        _rt.Counters.MsgsIn++;

        // 同步码
        var bare = PrefixRx.Replace(text, "").Trim();
        var bareHead = (bare.Split(new[] { ' ', '\u3000' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "").ToLowerInvariant();
        if (SyncHeads.Contains(bareHead))
        {
            var rest = string.Join(" ", bare.Split(new[] { ' ', '\u3000' }, StringSplitOptions.RemoveEmptyEntries).Skip(1)).Trim();
            var srv = rest.Length > 0
                ? cfg.Servers.FirstOrDefault(s => _cmds.NameOf(s).Equals(rest, StringComparison.OrdinalIgnoreCase) || s.InstanceId.ToString() == rest)
                : bound;
            if (srv == null)
            {
                await _rt.ReplyAsync(ctx, kind == "c2c" ? "单聊里不知道你要哪台服的同步码，发「同步码 <服名>」。" : CmdText.NotBoundHere(ctx.Where));
                return;
            }
            if (string.IsNullOrWhiteSpace(srv.SyncCode))
            {
                await _rt.ReplyAsync(ctx, $"「{_cmds.NameOf(srv)}」还没设置同步码，让服主去插件面板补一下。");
                return;
            }
            await _rt.ReplyAsync(ctx, srv.SyncCode);
            return;
        }

        // 带前缀
        if (Commands.IsCommand(text))
        {
            var inner = PrefixRx.Replace(text, "").Trim();
            var head = (inner.Split(new[] { ' ', '\u3000' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "").ToLowerInvariant();
            var bang = text.StartsWith("!") || text.StartsWith("！");

            var custom = cfg.Qq.CustomCommands.FirstOrDefault(c => (c.Name ?? "").ToLowerInvariant() == head);
            if (custom != null && await RunCustomAsync(custom, ctx, bound)) return;

            if (Commands.IsKnown(head))
            {
                if (await _cmds.RunAsync(text, ctx)) return;
            }

            if (bound != null) { await RunGameCommandAsync(bound, inner, ctx); return; }

            if (kind != "c2c") await _rt.ReplyAsync(ctx, CmdText.NotBoundHere(ctx.Where));
            return;
        }

        // 不带前缀：命令频道/群/单聊里也认
        var custom2 = cfg.Qq.CustomCommands.FirstOrDefault(c => (c.Name ?? "").ToLowerInvariant() == bareHead);
        if (custom2 != null && await RunCustomAsync(custom2, ctx, bound)) return;

        if (Commands.IsKnown(bareHead))
        {
            if (await _cmds.RunAsync(text, ctx)) return;
        }

        if (kind == "c2c" && !_cmds.IsOwner(ctx))
        {
            await _rt.ReplyAsync(ctx, CmdText.Help);
            return;
        }

        // 普通发言：接到服务器的群里就转进游戏聊天
        if (bound != null && bound.ChatBridge && text.Length > 0)
        {
            if (!_hub.IsRunning(bound.InstanceId))
            {
                await _rt.ReplyAsync(ctx, CmdText.NotOnline(_cmds.NameOf(bound)));
                return;
            }
            var plain = Regex.Replace(text, @"\s+", " ").Trim();
            _hub.SendCommand(bound.InstanceId, $"say [QQ] {displayName}: {plain}");
            _rt.Counters.MsgsIn++;
            return;
        }

        if (kind == "c2c") await _rt.ReplyAsync(ctx, CmdText.Help);
    }

    private static string Tail(string s, int n) => string.IsNullOrEmpty(s) ? "" : (s.Length <= n ? s : s[^n..]);

    private static string KindName(string kind) => kind switch
    {
        "group" => "群@",
        "c2c" => "单聊",
        _ => "频道@"
    };

    // ---------- 游戏命令 ----------

    private async Task RunGameCommandAsync(ServerSection srv, string rawCmd, MsgContext ctx)
    {
        var cmd = rawCmd.TrimStart('/').Trim();
        if (cmd.Length == 0)
        {
            await _rt.ReplyAsync(ctx, "/ 后面要跟命令，例如 /time set day。");
            return;
        }
        if (!_cmds.IsOwner(ctx))
        {
            await _rt.ReplyAsync(ctx, CmdText.NotOwner);
            return;
        }
        if (!_hub.IsRunning(srv.InstanceId))
        {
            await _rt.ReplyAsync(ctx, CmdText.NotOnline(_cmds.NameOf(srv)));
            return;
        }
        if (!srv.AllowCmd)
        {
            await _rt.ReplyAsync(ctx, $"「{_cmds.NameOf(srv)}」没开「允许执行命令」，去插件面板里打开。");
            return;
        }
        var (real, times) = Commands.ParseBatch(cmd);
        if (real.Length == 0)
        {
            await _rt.ReplyAsync(ctx, "批量要写在命令后面，例如 /summon zombie ~ ~ ~ x5。");
            return;
        }

        var output = "";
        var timedOut = false;
        for (var i = 0; i < times; i++)
        {
            var r = await _hub.SendCommandWithOutputAsync(srv.InstanceId, real);
            if (!r.ok)
            {
                await _rt.ReplyAsync(ctx, "下发失败了，看看服务器连着没。");
                return;
            }
            if (r.timeout) timedOut = true;
            if (!string.IsNullOrWhiteSpace(r.output)) output = r.output;
        }
        _rt.Log("info", $"QQ 执行：{_cmds.NameOf(srv)} ← {real}{(times > 1 ? $" ×{times}" : "")}");

        var head = times > 1
            ? $"已在「{_cmds.NameOf(srv)}」连续执行 {times} 次：/{real}"
            : $"已在「{_cmds.NameOf(srv)}」执行：/{real}";
        var body = (output ?? "").Trim();
        var tail = "";
        if (body.Length > 0)
        {
            var cut = body.Length > 900 ? body[..900] + "\n…（输出太长，截断了）" : body;
            tail = "\n" + cut;
        }
        else if (timedOut) tail = "\n（服务器没回显，这条命令可能没有输出）";
        await _rt.ReplyAsync(ctx, head + tail);
    }

    private async Task<bool> RunCustomAsync(CustomCommand custom, MsgContext ctx, ServerSection? bound)
    {
        var cfg = _rt.Settings.Current;
        if (cfg.Qq.CustomOwnerOnly && !_cmds.IsOwner(ctx))
        {
            await _rt.ReplyAsync(ctx, CmdText.NotOwner);
            return true;
        }
        if (bound == null)
        {
            await _rt.ReplyAsync(ctx, ctx.IsDm ? "自定义命令要在接了服务器的群/频道里用。" : CmdText.NotBoundHere(ctx.Where));
            return true;
        }
        if (!_hub.IsRunning(bound.InstanceId))
        {
            await _rt.ReplyAsync(ctx, CmdText.NotOnline(_cmds.NameOf(bound)));
            return true;
        }
        var body = (custom.Cmd ?? "").TrimStart('/');
        _hub.SendCommand(bound.InstanceId, body, ctx.DisplayName);
        _rt.Log("info", $"自定义命令 {custom.Name} → {_cmds.NameOf(bound)} ← {body}");
        await _rt.ReplyAsync(ctx, $"已在「{_cmds.NameOf(bound)}」执行：/{body}");
        return true;
    }
}

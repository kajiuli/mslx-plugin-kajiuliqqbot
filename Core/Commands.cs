using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

public static class CmdText
{
    public static string Help => string.Join("\n", new[]
    {
        "机器人命令（中文）",
        "状态 — 所有服务器在线情况",
        "玩家 <服名> — 这台服当前在线玩家",
        "绑定 <玩家名> — 给验证码，进服在公屏发一遍才算绑上（证明是本人）",
        "解绑 — 解除绑定",
        "我是谁 — 看自己的 openid 和绑定",
        "同步码 — 看这台服的同步码（在对应群/频道里发）",
        "帮助 — 再看一遍这个列表",
        "—— 仅服主 ——",
        "绑定群 <服名> — 把当前群接到这台服（发「绑定群 取消」解绑）",
        "绑定频道 <服名> — 把当前频道接到这台服",
        "说话 <服名> <内容> — 往游戏里说话",
        "执行 <服名> <原版命令> — 跨服执行命令",
        "开服 / 停服 / 重启 <服名>",
        "白名单 列表 / 白名单 加 <玩家> / 白名单 删 <玩家>",
        "踢 <玩家> [理由] / 封 <玩家> [理由] / 解封 <玩家>",
        "tps <服名> — 看服务器卡不卡",
        "播报 <内容> — 发一条播报到这个群的群公告",
        "—— 游戏命令 ——",
        "在群里 @我 直接发 /time set day 这类英文命令，就作用这台服。",
        "命令末尾加 x5 就连着执行 5 次，例如 /summon zombie ~ ~ ~ x5"
    });

    public const string NoServer = "现在还没有接入任何服务器，去插件面板里把实例和群/频道配上。";
    public static string NotFound(string kw) => $"没找到叫「{kw}」的服务器，发「状态」看有哪些。";
    public static string NotOnline(string name) => $"**{name}** 现在没连上，先「开服」一下。";
    public const string NotOwner = "这个命令只有服主能用。";
    public static string Bound(string mc) => $"已绑定：你的 QQ 账号 ↔ **{mc}**";
    public static string BoundOffline(string mc) => $"已绑定 **{mc}**（这个玩家现在不在线，等你进服就生效）";
    public static string BindUsed(string mc, string who) => $"**{mc}** 已经绑在 {who} 的 QQ 上了。一个游戏角色只能绑一个 QQ，想换人得先让 {who} 解绑。";
    public static string NeedRegister(string mc, string url) =>
        $"**{mc}** 还没在通行证注册，这样进不了服，也绑不上。\n先去注册（注册时游戏 ID 就填这个名字）：{(string.IsNullOrWhiteSpace(url) ? "去服务器面板问服主要注册地址" : url)}";
    public static string Switched(string oldMc, string newMc) => $"你原来绑的是 **{oldMc}**，现在改成 **{newMc}**。";
    public const string NoArg = "要带名字，例如「绑定 Steve」。";
    public const string NoBinding = "你还没绑定，发「绑定 <你的游戏名>」。";
    public static string Unbound(string mc) => $"已解除和 **{mc}** 的绑定。";
    public static string Whoami(string id, string mc) => $"你的 openid：\n{id}\n绑定玩家：{(string.IsNullOrEmpty(mc) ? "还没绑定" : "**" + mc + "**")}";
    public const string StatusTitle = "服务器状态";
    public const string Empty = "（空）";
    public static string CmdSent(string name, string cmd) => $"已在 **{name}** 执行：/{cmd}";
    public static string CmdSentTimes(string name, string cmd, int n) => $"已在 **{name}** 连续执行 {n} 次：/{cmd}";
    public static string SaySent(string name) => $"已发到 **{name}** 的聊天栏。";
    public static string StopSent(string name) => $"正在关闭 **{name}**，稍等几秒。";
    public static string RestartSent(string name) => $"正在重启 **{name}**，起来后会自动重连。";
    public static string StartSent(string name) => $"正在启动 **{name}**…";
    public static string MslxFail(string msg) => $"MSLX 返回失败：{msg}";
    public const string AlreadyOnline = "已经在线了。";
    public const string GroupBound = "已把这个群接到 **{0}**，之后这里的 @ 和播报都归它。";
    public const string GroupUnbound = "已把这个群和 **{0}** 断开。";
    public const string ChannelBound = "已把这个频道接到 **{0}**。";
    public const string ChannelUnbound = "已把这个频道和 **{0}** 断开。";
    public const string NoBindTarget = "这是单聊，没法绑定群/频道，去群里或频道里发。";
    public static string NotBoundHere(string where) => $"这个{where}还没接服务器。服主在这里发「绑定{(where.StartsWith("群") ? "群" : "频道")} <服名>」就行。";
}

public class Commands
{
    private readonly BotRuntime _rt;
    private readonly ServerHub _hub;
    private readonly Func<MsgContext, string, Task> _reply;

    private static readonly Regex Prefix = new(@"^[/!！／]\s*", RegexOptions.Compiled);

    public static readonly HashSet<string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        "help", "帮助", "?",
        "status", "状态", "查信息", "信息", "info",
        "list", "玩家", "在线",
        "bind", "绑定",
        "unbind", "解绑",
        "whoami", "我是谁",
        "say", "说话",
        "cmd", "命令", "执行",
        "stop", "停服", "关服",
        "restart", "重启",
        "start", "开服",
        "绑定群", "绑定频道", "bindgroup", "bindchannel",
        "sync", "同步码",
        "白名单", "whitelist", "踢", "kick", "封", "ban", "解封", "pardon", "tps", "播报"
    };

    public static readonly HashSet<string> McCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        "advancement","attribute","ban","ban-ip","banlist","bossbar","clear","clone","damage","data",
        "datapack","debug","defaultgamemode","deop","difficulty","effect","enchant","execute","experience",
        "fill","fillbiome","forceload","function","gamemode","gamerule","give","help","item","jfr","kick",
        "kill","list","locate","loot","me","msg","op","pardon","particle","playsound","publish","random",
        "recipe","reload","return","ride","save-all","save-off","save-on","say","schedule","scoreboard",
        "seed","setblock","setidletimeout","setworldspawn","spawnpoint","spectate","spreadplayers","stop",
        "stopsound","summon","tag","team","teammsg","teleport","tell","tellraw","tick","time","title","tm",
        "tp","transfer","trigger","version","weather","whitelist","worldborder","xp","listbans"
    };

    public Commands(BotRuntime rt, ServerHub hub, Func<MsgContext, string, Task> reply)
    {
        _rt = rt;
        _hub = hub;
        _reply = reply;
    }

    public static bool IsCommand(string text) => Prefix.IsMatch(text.Trim());
    public static bool IsKnown(string head) => Names.Contains(head);
    public static bool IsMcCommand(string head) => McCommands.Contains(head);

    public bool IsOwner(MsgContext ctx)
    {
        var list = _rt.Settings.Current.Qq.OwnerOpenIds;
        if (list.Count == 0) return true; // 还没填服主 openid 时不锁
        if (list.Contains(ctx.UserOpenId)) return true;
        if (ctx.Kind == "guild") return list.Contains(ctx.DisplayName); // 频道里配的是 QQ 号/昵称
        return false;
    }

    private List<ServerSection> Servers => _rt.Settings.Current.Servers;

    public string NameOf(ServerSection s) =>
        string.IsNullOrWhiteSpace(s.Name) ? _hub.NameOf(s.InstanceId) : s.Name;

    /// <summary>当前群/频道接的服务器，没接就是 null</summary>
    private ServerSection? BoundOf(MsgContext ctx) =>
        ctx.Kind == "c2c" ? null : _rt.Settings.Current.ServerOfTarget(ctx.Kind == "group" ? ctx.TargetId : "", ctx.ChannelId);

    private (ServerSection? srv, string error, string kw) FindServer(string arg, ServerSection? dflt = null)
    {
        var list = Servers;
        if (list.Count == 0) return (null, "empty", "");
        var kw = (arg ?? "").Trim();
        if (kw.Length == 0)
        {
            // 群里 / 频道里没写服名：默认就是这里接的那台，没接才要求带名字
            if (dflt != null && list.Any(s => s.InstanceId == dflt.InstanceId)) return (dflt, "", "");
            if (list.Count == 1) return (list[0], "", "");
            return (null, "needArg", "");
        }
        var low = kw.ToLowerInvariant();
        var exact = list.FirstOrDefault(s => NameOf(s).ToLowerInvariant() == low || s.InstanceId.ToString() == low);
        if (exact != null) return (exact, "", kw);
        var prefix = list.FirstOrDefault(s => s.InstanceId.ToString().StartsWith(low) || NameOf(s).ToLowerInvariant().Contains(low));
        if (prefix != null) return (prefix, "", kw);
        return (null, "notFound", kw);
    }

    /// <summary>服名可能带空格，先按已知名字整段匹配，退化成按空格切</summary>
    private (ServerSection? srv, string rest) SplitServerAndRest(string argLine, ServerSection? dflt = null)
    {
        var line = (argLine ?? "").Trim();
        foreach (var s in Servers.OrderByDescending(x => NameOf(x).Length))
        {
            var name = NameOf(s);
            if (name.Length == 0) continue;
            if (line.StartsWith(name, StringComparison.OrdinalIgnoreCase))
            {
                var rest = line[name.Length..];
                if (rest.Length == 0 || char.IsWhiteSpace(rest[0])) return (s, rest.Trim());
            }
        }
        var m = Regex.Match(line, @"^(\S+)\s*([\s\S]*)$");
        if (!m.Success) return (dflt, "");
        var found = FindServer(m.Groups[1].Value);
        // 第一个词不是服名：如果这里已经接了服务器，就整句当成内容
        if (found.srv == null && dflt != null) return (dflt, line);
        return (found.srv, m.Groups[2].Value.Trim());
    }

    public string StatusText()
    {
        var list = Servers;
        if (list.Count == 0) return CmdText.NoServer;
        var lines = new List<string> { CmdText.StatusTitle };
        foreach (var s in list)
        {
            var rt = _rt.Servers.TryGetValue(s.InstanceId, out var r) ? r : null;
            var running = _hub.IsRunning(s.InstanceId);
            var dot = running ? "🟢" : "⚫";
            var extra = running ? $"{rt?.PlayerCount ?? _hub.OnlinePlayers(s.InstanceId).Count} 人在线" : "离线";
            lines.Add($"{dot} {NameOf(s)} · {extra}");
        }
        return string.Join("\n", lines);
    }

    /// <summary>返回 true 表示这条消息已经被当命令处理掉了</summary>
    public async Task<bool> RunAsync(string text, MsgContext ctx)
    {
        var raw = Prefix.Replace(text.Trim(), "");
        var parts = raw.Split(new[] { ' ', '\t', '　' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return false;
        var name = parts[0].ToLowerInvariant();
        var argLine = string.Join(" ", parts.Skip(1)).Trim();

        switch (name)
        {
            case "help":
            case "帮助":
            case "?":
                await _reply(ctx, CmdText.Help);
                return true;

            case "status":
            case "状态":
            case "查信息":
            case "信息":
            case "info":
                await _reply(ctx, StatusText());
                return true;

            case "sync":
            case "同步码":
            {
                var srv = _rt.Settings.Current.ServerOfTarget(ctx.Kind == "group" ? ctx.TargetId : "", ctx.ChannelId);
                if (srv == null) { await _reply(ctx, CmdText.NotBoundHere(ctx.Where)); return true; }
                if (string.IsNullOrWhiteSpace(srv.SyncCode)) { await _reply(ctx, $"「{NameOf(srv)}」还没设置同步码，让服主去插件面板补一下。"); return true; }
                await _reply(ctx, srv.SyncCode);
                return true;
            }

            case "list":
            case "玩家":
            case "在线":
            {
                var found = FindServer(argLine, BoundOf(ctx));
                if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
                if (found.error == "needArg") { await _reply(ctx, "要带服名，例如「玩家 主服务器」。"); return true; }
                if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(found.kw)); return true; }
                var s = found.srv!;
                if (!_hub.IsRunning(s.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(s))); return true; }
                var players = _hub.OnlinePlayers(s.InstanceId);
                await _reply(ctx, $"{NameOf(s)} 在线 {players.Count} 人\n{(players.Count == 0 ? CmdText.Empty : string.Join("、", players))}");
                return true;
            }

            case "白名单":
            case "whitelist":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer("", BoundOf(ctx));
                if (found.error != "") { await _reply(ctx, found.error == "empty" ? CmdText.NoServer : CmdText.NotBoundHere(ctx.Where)); return true; }
                var s = found.srv!;
                if (!_hub.IsRunning(s.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(s))); return true; }

                var m = Regex.Match(argLine ?? "", @"^(?:(加|添加|增加|add|删|删除|移除|remove|列表|list)\s*)?([\s\S]*)$", RegexOptions.IgnoreCase);
                var op = (m.Groups[1].Value ?? "").ToLowerInvariant();
                var who = (m.Groups[2].Value ?? "").Trim();
                string action;
                if (op is "" or "列表" or "list") action = "whitelist_list";
                else if (op is "加" or "添加" or "增加" or "add") action = "whitelist_add";
                else action = "whitelist_remove";

                if (action != "whitelist_list" && !Regex.IsMatch(who, "^[A-Za-z0-9_]{1,16}$"))
                {
                    await _reply(ctx, "要带玩家名，例如「白名单 加 Steve」。");
                    return true;
                }
                string cmd;
                try { cmd = AdminActions.Build(action, who, "", ""); }
                catch (ArgumentException ex) { await _reply(ctx, ex.Message); return true; }
                var r = await _hub.SendCommandWithOutputAsync(s.InstanceId, cmd, AdminActions.WaitMs(action));
                var tail = string.IsNullOrWhiteSpace(r.output) ? "（没有回显，去面板看日志）" : r.output;
                await _reply(ctx, $"**{NameOf(s)}** · 白名单\n{tail}");
                return true;
            }

            case "踢":
            case "kick":
            case "封":
            case "ban":
            case "解封":
            case "pardon":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer("", BoundOf(ctx));
                if (found.error != "") { await _reply(ctx, found.error == "empty" ? CmdText.NoServer : CmdText.NotBoundHere(ctx.Where)); return true; }
                var s = found.srv!;
                if (!_hub.IsRunning(s.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(s))); return true; }

                var action = name switch
                {
                    "踢" or "kick" => "kick",
                    "封" or "ban" => "ban",
                    _ => "pardon"
                };
                var seg = (argLine ?? "").Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var who = seg.Length > 0 ? seg[0] : "";
                var why = seg.Length > 1 ? seg[1] : "";
                if (!Regex.IsMatch(who, "^[A-Za-z0-9_]{1,16}$"))
                {
                    await _reply(ctx, $"要带玩家名，例如「{parts[0]} Steve 公屏刷屏」。");
                    return true;
                }
                string cmd;
                try { cmd = AdminActions.Build(action, who, why, ""); }
                catch (ArgumentException ex) { await _reply(ctx, ex.Message); return true; }
                var r = await _hub.SendCommandWithOutputAsync(s.InstanceId, cmd, 2500);
                await _reply(ctx, $"已在 **{NameOf(s)}** 执行：/{cmd}\n{(string.IsNullOrWhiteSpace(r.output) ? "（没有回显）" : r.output)}");
                return true;
            }

            case "tps":
            {
                var found = FindServer(argLine, BoundOf(ctx));
                if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
                if (found.error == "needArg") { await _reply(ctx, "要带服名，例如「tps 主服务器」。"); return true; }
                if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(found.kw)); return true; }
                var s = found.srv!;
                if (!_hub.IsRunning(s.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(s))); return true; }
                var r = await _hub.SendCommandWithOutputAsync(s.InstanceId, "forge tps", 3000);
                await _reply(ctx, $"**{NameOf(s)}** · TPS\n{(string.IsNullOrWhiteSpace(r.output) ? "这台服没有 forge tps 命令，换成 /tps 或看面板日志。" : r.output)}");
                return true;
            }

            case "播报":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer("", BoundOf(ctx));
                if (found.error != "") { await _reply(ctx, found.error == "empty" ? CmdText.NoServer : CmdText.NotBoundHere(ctx.Where)); return true; }
                var text2 = (argLine ?? "").Trim();
                if (text2.Length == 0) { await _reply(ctx, "要带内容，例如「播报 今晚八点维护」。"); return true; }
                await _rt.NotifyAsync(found.srv!, text2.Length > 300 ? text2[..300] : text2);
                await _reply(ctx, $"已播报到「{NameOf(found.srv!)}」的群/频道。");
                return true;
            }

            case "bind":
            case "绑定":
            {
                var mc = argLine.Trim();
                if (mc.Length == 0) { await _reply(ctx, CmdText.NoArg); return true; }
                if (!Regex.IsMatch(mc, "^[A-Za-z0-9_]{3,16}$"))
                {
                    await _reply(ctx, "玩家名只能是 3–16 位字母数字下划线。");
                    return true;
                }
                var prev = _rt.Bindings.ByOpenId(ctx.UserOpenId);
                var taken = _rt.Bindings.ByMc(mc);
                if (taken != null && taken.OpenId != ctx.UserOpenId)
                {
                    await _reply(ctx, CmdText.BindUsed(mc, string.IsNullOrEmpty(taken.QqName) ? "别人" : taken.QqName));
                    return true;
                }
                var profile = await LookupProfileAsync(mc);
                if (profile.missing)
                {
                    await _reply(ctx, CmdText.NeedRegister(mc, _rt.Settings.Current.Qq.Auth.RegisterUrl));
                    return true;
                }
                if (prev != null && prev.Mc.Equals(mc, StringComparison.OrdinalIgnoreCase))
                {
                    await _reply(ctx, $"你已经绑过 {mc} 了，不用重复绑。");
                    return true;
                }
                // 不直接绑：先给验证码，必须用这个角色在游戏里发一遍，才认定是本人
                var pending = _rt.CreatePendingBind(ctx, mc, profile.id);
                var head = prev != null ? $"你原来绑的是 {prev.Mc}，确认是本人后会自动换成 {mc}。\n" : "";
                await _reply(ctx,
                    $"{head}身份校验：\n请用 {mc} 这个角色进服，在游戏公屏里发一次这串数字：\n{pending.Code}\n" +
                    "10 分钟内有效；发完这里会收到「绑定成功」。");
                return true;
            }

            case "unbind":
            case "解绑":
            {
                var prev = _rt.Bindings.ByOpenId(ctx.UserOpenId);
                if (prev == null) { await _reply(ctx, CmdText.NoBinding); return true; }
                _rt.Bindings.Unbind(ctx.UserOpenId);
                await _reply(ctx, CmdText.Unbound(prev.Mc));
                return true;
            }

            case "whoami":
            case "我是谁":
            {
                var b = _rt.Bindings.ByOpenId(ctx.UserOpenId);
                await _reply(ctx, CmdText.Whoami(ctx.UserOpenId, b?.Mc ?? ""));
                return true;
            }

            case "绑定群":
            case "bindgroup":
                return await BindTargetAsync(ctx, true, argLine);

            case "绑定频道":
            case "bindchannel":
                return await BindTargetAsync(ctx, false, argLine);

            case "say":
            case "说话":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var (srv, rest) = SplitServerAndRest(argLine, BoundOf(ctx));
                if (srv == null) { await _reply(ctx, "格式：「说话 <服名> <内容>」"); return true; }
                if (rest.Length == 0) { await _reply(ctx, "要说话的内容呢，格式：「说话 <服名> <内容>」"); return true; }
                if (!_hub.IsRunning(srv.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(srv))); return true; }
                _hub.SendCommand(srv.InstanceId, $"say [QQ] {(string.IsNullOrEmpty(ctx.DisplayName) ? "服主" : ctx.DisplayName)}: {rest}");
                await _reply(ctx, CmdText.SaySent(NameOf(srv)));
                return true;
            }

            case "cmd":
            case "命令":
            case "执行":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var (srv, rest) = SplitServerAndRest(argLine, BoundOf(ctx));
                if (srv == null) { await _reply(ctx, "格式：「执行 <服名> <原版命令>」，例如「执行 main time set day」"); return true; }
                if (rest.Length == 0) { await _reply(ctx, "要执行的命令呢，格式：「执行 <服名> <原版命令>」"); return true; }
                if (!_hub.IsRunning(srv.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(srv))); return true; }
                if (!srv.AllowCmd) { await _reply(ctx, $"「{NameOf(srv)}」没开「允许执行命令」，去插件面板里打开。"); return true; }
                var (cmd, times) = ParseBatch(rest.TrimStart('/'));
                if (cmd.Length == 0) { await _reply(ctx, "批量要写在命令后面，例如 /summon zombie ~ ~ ~ x5。"); return true; }

                var lastOutput = "";
                var timedOut = false;
                for (var i = 0; i < times; i++)
                {
                    var r = await _hub.SendCommandWithOutputAsync(srv.InstanceId, cmd);
                    if (!r.ok) { await _reply(ctx, "发送失败，看看这台服是不是刚停。"); return true; }
                    if (r.timeout) timedOut = true;
                    if (!string.IsNullOrWhiteSpace(r.output)) lastOutput = r.output;
                }
                var head = times > 1 ? CmdText.CmdSentTimes(NameOf(srv), cmd, times) : CmdText.CmdSent(NameOf(srv), cmd);
                var tail = "";
                if (!string.IsNullOrWhiteSpace(lastOutput))
                {
                    var cut = lastOutput.Length > 900 ? lastOutput[..900] + "\n…（输出太长，截断了）" : lastOutput;
                    tail = "\n" + cut;
                }
                else if (timedOut) tail = "\n（服务器没回显，这条命令可能没有输出）";
                await _reply(ctx, head + tail);
                return true;
            }

            case "stop":
            case "停服":
            case "关服":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer(argLine, BoundOf(ctx));
                if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
                if (found.error == "needArg") { await _reply(ctx, "要带服名，例如「停服 主服务器」。"); return true; }
                if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(argLine)); return true; }
                var s = found.srv!;
                if (!_hub.IsRunning(s.InstanceId)) { await _reply(ctx, CmdText.NotOnline(NameOf(s))); return true; }
                _hub.StopInstance(s.InstanceId);
                await _reply(ctx, CmdText.StopSent(NameOf(s)));
                return true;
            }

            case "restart":
            case "重启":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer(argLine, BoundOf(ctx));
                if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
                if (found.error == "needArg") { await _reply(ctx, "要带服名，例如「重启 主服务器」。"); return true; }
                if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(argLine)); return true; }
                var s = found.srv!;
                if (_hub.IsRunning(s.InstanceId))
                {
                    _hub.StopInstance(s.InstanceId);
                    await Task.Delay(1200);
                    var r0 = _hub.StartInstance(s.InstanceId);
                    if (!r0.ok) _rt.Log("warn", $"重启 {NameOf(s)} 时启动没成功：{r0.msg}");
                    await _reply(ctx, CmdText.RestartSent(NameOf(s)));
                    return true;
                }
                var rr = _hub.StartInstance(s.InstanceId);
                await _reply(ctx, rr.ok ? CmdText.StartSent(NameOf(s)) : CmdText.MslxFail(rr.msg));
                return true;
            }

            case "start":
            case "开服":
            {
                if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }
                var found = FindServer(argLine, BoundOf(ctx));
                if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
                if (found.error == "needArg") { await _reply(ctx, "要带服名，例如「开服 主服务器」。"); return true; }
                if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(argLine)); return true; }
                var s = found.srv!;
                if (_hub.IsRunning(s.InstanceId)) { await _reply(ctx, $"「{NameOf(s)}」{CmdText.AlreadyOnline}"); return true; }
                var r = _hub.StartInstance(s.InstanceId);
                await _reply(ctx, r.ok ? CmdText.StartSent(NameOf(s)) : CmdText.MslxFail(r.msg));
                return true;
            }
        }
        return false;
    }

    /// <summary>把当前群/频道接到某台服，或者「绑定群 取消」解绑</summary>
    private async Task<bool> BindTargetAsync(MsgContext ctx, bool isGroup, string argLine)
    {
        var where = isGroup ? "群" : "频道";
        if (ctx.IsDm) { await _reply(ctx, CmdText.NoBindTarget); return true; }
        if (!IsOwner(ctx)) { await _reply(ctx, CmdText.NotOwner); return true; }

        var cfg = _rt.Settings.Current;
        var current = isGroup ? cfg.ServerOfGroup(ctx.TargetId) : cfg.ServerOfChannel(ctx.ChannelId);
        var arg = (argLine ?? "").Trim();

        if (arg == "取消" || arg == "解除" || arg == "-")
        {
            if (current == null) { await _reply(ctx, $"这个{where}本来就没接服务器。"); return true; }
            if (isGroup) current.GroupOpenId = ""; else current.ChannelId = "";
            _rt.Settings.Save(cfg);
            await _reply(ctx, string.Format(isGroup ? CmdText.GroupUnbound : CmdText.ChannelUnbound, NameOf(current)));
            return true;
        }

        var found = FindServer(arg);
        if (found.error == "empty") { await _reply(ctx, CmdText.NoServer); return true; }
        if (found.error == "needArg")
        {
            await _reply(ctx, current != null
                ? $"这个{where}现在接着「{NameOf(current)}」。要换服发「绑定{where} <服名>」，不想接了就发「绑定{where} 取消」。"
                : $"要带服名，例如「绑定{where} 主服务器」。");
            return true;
        }
        if (found.error == "notFound") { await _reply(ctx, CmdText.NotFound(arg)); return true; }
        var srv = found.srv!;

        // 一个群/频道只接一台服
        if (isGroup)
        {
            foreach (var s in cfg.Servers) if (s.GroupOpenId == ctx.TargetId && s.InstanceId != srv.InstanceId) s.GroupOpenId = "";
            srv.GroupOpenId = ctx.TargetId;
        }
        else
        {
            foreach (var s in cfg.Servers) if (s.ChannelId == ctx.ChannelId && s.InstanceId != srv.InstanceId) s.ChannelId = "";
            srv.ChannelId = ctx.ChannelId;
        }
        _rt.Settings.Save(cfg);
        _rt.Log("info", $"{where} {ctx.TargetId} 已绑定到 {NameOf(srv)}");
        await _reply(ctx, string.Format(isGroup ? CmdText.GroupBound : CmdText.ChannelBound, NameOf(srv)));
        return true;
    }

    public static (string cmd, int times) ParseBatch(string raw)
    {
        var cmd = (raw ?? "").Trim();
        var times = 1;
        var m = Regex.Match(cmd, @"\s+[x*](\d{1,5})$", RegexOptions.IgnoreCase);
        if (m.Success)
        {
            times = Math.Clamp(int.TryParse(m.Groups[1].Value, out var n) ? n : 1, 1, 100);
            cmd = cmd[..m.Index].Trim();
        }
        return (cmd, times);
    }

    /// <summary>绑定前先确认这个名字在通行证里注册过；没配通行证地址就直接放行</summary>
    /// <summary>
    /// 用通行证（authlib-injector / bless skin）查这个名字注册过没。
    /// 注意：ApiRoot 是完整根地址（形如 https://auth.mc-user.com:233/&lt;站点ID&gt;），
    /// 只能往后拼路径，不能截掉最后那段 ID，否则它就不是任何服务器的通行证了。
    /// </summary>
    public async Task<(bool missing, string id)> LookupProfileAsync(string mc)
    {
        var auth = _rt.Settings.Current.Qq.Auth;
        if (string.IsNullOrWhiteSpace(auth.ApiRoot)) return (false, "");
        var root = auth.ApiRoot.Trim().TrimEnd('/');

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "MSLX-KajiuliQqBot/1.7");

        // 标准 Yggdrasil 写法：POST {root}/api/profiles/minecraft，body 是名字数组
        try
        {
            var body = new StringContent(
                Newtonsoft.Json.JsonConvert.SerializeObject(new[] { mc }),
                System.Text.Encoding.UTF8, "application/json");
            using var res = await http.PostAsync($"{root}/api/profiles/minecraft", body);
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent) return (true, "");
            if (res.IsSuccessStatusCode)
            {
                var arr = JToken.Parse(await res.Content.ReadAsStringAsync()) as JArray;
                if (arr == null || arr.Count == 0) return (true, "");
                var id0 = arr[0]?["id"]?.Value<string>() ?? "";
                return (false, id0);
            }
            _rt.Log("warn", $"通行证 POST 查询返回 {(int)res.StatusCode}，改用 GET 再试一次");
        }
        catch (Exception ex)
        {
            _rt.Log("warn", $"通行证 POST 查询失败：{ex.Message}");
        }

        // 有些实现只支持 GET {root}/api/profiles/minecraft/<name>
        try
        {
            using var res = await http.GetAsync($"{root}/api/profiles/minecraft/{Uri.EscapeDataString(mc)}");
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent) return (true, "");
            if (!res.IsSuccessStatusCode) return (false, "");
            var json = JToken.Parse(await res.Content.ReadAsStringAsync());
            if (json is JArray arr && arr.Count == 0) return (true, "");
            var id = json is JArray a ? a[0]?["id"]?.Value<string>() ?? "" : json["id"]?.Value<string>() ?? "";
            return (false, id);
        }
        catch (Exception ex)
        {
            _rt.Log("warn", $"通行证 GET 查询失败：{ex.Message}");
            return (false, "");
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using MSLX.Plugin.KajiuliQqBot.Core;
using MSLX.SDK.Interfaces;
using MSLX.SDK.IServices;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Controllers;

[ApiController]
[Route("api/plugin/mslx-plugin-kajiuli-qqbot/qq")]
public class QqController : ControllerBase
{
    // 只用 IServiceProvider 拿依赖：某个服务缺失时接口仍能返回，不至于整页 500
    private readonly IServiceProvider _sp;

    public QqController(IServiceProvider sp)
    {
        _sp = sp;
        MSLXPluginEntry.Instance?.EnsureAttached();
    }

    private IInstanceLifecycleService? Life => _sp.GetService(typeof(IInstanceLifecycleService)) as IInstanceLifecycleService;
    private IServerConfigBridge Servers => SDK.MSLX.Config.Servers;

    private static BotRuntime? Rt => MSLXPluginEntry.Instance?.Runtime;

    private static IActionResult Json(object? data) => new OkObjectResult(new { code = 200, message = "ok", data });
    private static IActionResult Fail(string msg) => new OkObjectResult(new { code = 400, message = msg, data = (object?)null });

    // ---------- 状态 ----------

    [HttpGet("status")]
    public IActionResult Status()
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        var cfg = rt.Settings.Current;
        return Json(new
        {
            qq = new
            {
                status = rt.Gateway?.Status ?? "off",
                error = rt.Gateway?.LastError ?? "",
                selfId = rt.Gateway?.SelfId ?? "",
                selfName = rt.Gateway?.SelfName ?? "",
                intents = cfg.Qq.Intents,
                appId = cfg.Qq.AppId,
                hasSecret = !string.IsNullOrWhiteSpace(cfg.Qq.AppSecret)
            },
            stats = new
            {
                msgsIn = rt.Counters.MsgsIn,
                msgsOut = rt.Counters.MsgsOut,
                cmds = rt.Counters.Cmds,
                cmdFail = rt.Counters.CmdFail,
                bindings = rt.Bindings.All().Count,
                startedAt = rt.Counters.StartedAt
            },
            servers = cfg.Servers.Select(s =>
            {
                var running = Life!.IsServerRunning((uint)s.InstanceId);
                var players = running ? Life!.GetOnlinePlayers((uint)s.InstanceId) : new List<string>();
                return new
                {
                    instanceId = s.InstanceId,
                    name = string.IsNullOrWhiteSpace(s.Name) ? NameOfInstance(s.InstanceId) : s.Name,
                    running,
                    players = players.Count,
                    playerList = players,
                    groupOpenId = s.GroupOpenId,
                    channelId = s.ChannelId,
                    chatBridge = s.ChatBridge,
                    allowCmd = s.AllowCmd,
                    syncCode = s.SyncCode,
                    events = s.Events
                };
            }),
            dataPath = rt.DataDir,
            configSource = rt.Settings.Source
        });
    }

    private string NameOfInstance(int id)
    {
        try
        {
            var info = Servers.GetServer((uint)id);
            if (info != null && !string.IsNullOrWhiteSpace(info.Name)) return info.Name;
        }
        catch { }
        return $"实例 {id}";
    }

    [HttpGet("instances")]
    public IActionResult Instances()
    {
        var list = Servers.GetServerList() ?? new List<MSLX.SDK.Models.McServerInfo.ServerInfo>();
        return Json(list.Select(s => new
        {
            id = s.ID,
            name = s.Name,
            running = Life!.IsServerRunning((uint)s.ID)
        }).OrderBy(x => x.id).ToList());
    }

    /// <summary>最近收到消息的群/单聊/频道，方便直接填进配置</summary>
    [HttpGet("recent")]
    public IActionResult Recent()
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        return Json(rt.RecentTargets());
    }

    // ---------- 配置 ----------

    [HttpGet("config")]
    public IActionResult GetConfig()
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        var cfg = rt.Settings.Current;
        return Json(new
        {
            config = cfg,
            hasSecret = !string.IsNullOrWhiteSpace(cfg.Qq.AppSecret),
            secretTail = Mask(cfg.Qq.AppSecret),
            configFile = rt.Settings.FilePath,
            /// panel = 读的是 MSLX 插件管理里的配置，data = 读的是数据目录里的镜像
            source = rt.Settings.Source
        });
    }

    /// <summary>重新读取 MSLX 插件管理里改过的配置，然后按新配置重连</summary>
    [HttpPost("config/reload")]
    public async Task<IActionResult> ReloadConfig()
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        rt.Settings.Load();
        var cfg = rt.Settings.Current;
        if (rt.Gateway != null) rt.Gateway.Intents = cfg.Qq.Intents;
        rt.Api.InvalidateToken();
        rt.Log("info", $"已重新读取配置（来源：{(rt.Settings.Source == "panel" ? "MSLX 插件配置" : "数据目录副本")}），实例 {cfg.Servers.Count} 个");
        await RestartGatewayAsync();
        return Json(new
        {
            config = cfg,
            hasSecret = !string.IsNullOrWhiteSpace(cfg.Qq.AppSecret),
            secretTail = Mask(cfg.Qq.AppSecret),
            source = rt.Settings.Source
        });
    }

    private static string Mask(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        if (s.Length < 12) return "已配置";
        return s[..4] + "…" + s[^4..];
    }

    public class SaveConfigRequest
    {
        public BotConfig? Config { get; set; }
        /// <summary>只改密钥时用，避免前端拿不到明文就覆盖掉</summary>
        public string? AppSecret { get; set; }
        public bool RestartGateway { get; set; } = true;
    }

    [HttpPost("config")]
    public async Task<IActionResult> SaveConfig([FromBody] SaveConfigRequest req)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        if (req?.Config == null) return Fail("没有收到配置内容");
        var cfg = req.Config;
        if (!string.IsNullOrWhiteSpace(req.AppSecret)) cfg.Qq.AppSecret = req.AppSecret!.Trim();
        else if (string.IsNullOrWhiteSpace(cfg.Qq.AppSecret)) cfg.Qq.AppSecret = rt.Settings.Current.Qq.AppSecret;

        rt.Settings.Save(cfg);
        if (rt.Gateway != null) rt.Gateway.Intents = cfg.Qq.Intents;
        rt.Api.InvalidateToken();
        rt.Log("info", "配置已保存");

        if (req.RestartGateway) await RestartGatewayAsync();
        return Json(new { saved = true, configFile = rt.Settings.FilePath });
    }

    public class SaveServerRequest
    {
        public ServerSection? Server { get; set; }
    }

    /// <summary>只保存一台服务器/群频道的配置，不动 QQ 连接、不需要翻到最上面</summary>
    [HttpPost("config/server")]
    public IActionResult SaveServer([FromBody] SaveServerRequest req)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        if (req?.Server == null) return Fail("没有收到服务器配置");
        var s = req.Server;
        if (s.InstanceId <= 0) return Fail("先选一个实例再保存");

        var cfg = rt.Settings.Current;
        var idx = cfg.Servers.FindIndex(x => x.InstanceId == s.InstanceId);
        if (idx < 0) cfg.Servers.Add(s);
        else cfg.Servers[idx] = s;

        // 一个群/频道只接一台服
        foreach (var other in cfg.Servers)
        {
            if (other.InstanceId == s.InstanceId) continue;
            if (!string.IsNullOrWhiteSpace(s.GroupOpenId) && other.GroupOpenId == s.GroupOpenId) other.GroupOpenId = "";
            if (!string.IsNullOrWhiteSpace(s.ChannelId) && other.ChannelId == s.ChannelId) other.ChannelId = "";
        }

        rt.Settings.Save(cfg);
        rt.Log("info", $"服务器「{(string.IsNullOrWhiteSpace(s.Name) ? "#" + s.InstanceId : s.Name)}」的配置已保存（QQ 连接没动）");
        return Json(new { saved = true, instanceId = s.InstanceId });
    }

    [HttpPost("gateway/restart")]    public async Task<IActionResult> RestartGateway()
    {
        await RestartGatewayAsync();
        return Json(new { status = Rt?.Gateway?.Status ?? "off" });
    }

    [HttpPost("gateway/stop")]
    public async Task<IActionResult> StopGateway()
    {
        if (Rt?.Gateway != null) await Rt.Gateway.StopAsync();
        return Json(new { status = "off" });
    }

    private static async Task RestartGatewayAsync()
    {
        var rt = Rt;
        if (rt?.Gateway == null) return;
        await rt.Gateway.StopAsync();
        rt.Gateway.ResetSession();
        var cfg = rt.Settings.Current;
        if (!string.IsNullOrWhiteSpace(cfg.Qq.AppId) && !string.IsNullOrWhiteSpace(cfg.Qq.AppSecret))
        {
            rt.Gateway.Intents = cfg.Qq.Intents;
            rt.Log("info", "正在按新配置连接 QQ");
            rt.Gateway.Start();
        }
        else
        {
            rt.Log("warn", "还没填 AppID / AppSecret，跳过连接");
        }
    }

    // ---------- 日志 / 测试 ----------

    [HttpGet("logs")]
    public IActionResult Logs([FromQuery] long after = 0, [FromQuery] int count = 200)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        return Ok(rt.Tail(count, after));
    }

    public class TestRequest
    {
        public string? GroupOpenId { get; set; }
        public string? ChannelId { get; set; }
        public string? Text { get; set; }
    }

    [HttpPost("test")]
    public async Task<IActionResult> Test([FromBody] TestRequest? req)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        var cfg = rt.Settings.Current;
        var group = req?.GroupOpenId;
        var channel = req?.ChannelId;
        if (string.IsNullOrWhiteSpace(group) && string.IsNullOrWhiteSpace(channel))
        {
            var s = cfg.Servers.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.GroupOpenId) || !string.IsNullOrWhiteSpace(x.ChannelId));
            if (s == null) return Fail("还没有配任何群/频道，先填一个");
            group = s.GroupOpenId;
            channel = s.ChannelId;
        }
        var text = string.IsNullOrWhiteSpace(req?.Text)
            ? $"[{DateTime.Now:HH:mm:ss}] 测试消息：看到这条说明 QQ 通路是好的。"
            : req!.Text!;
        try
        {
            if (!string.IsNullOrWhiteSpace(channel)) await rt.Api.SendChannelAsync(channel, text);
            if (!string.IsNullOrWhiteSpace(group)) await rt.Api.SendGroupAsync(group, text);
            return Json(new { sent = true, group, channel });
        }
        catch (Exception ex)
        {
            return Fail(ex.Message);
        }
    }

    /// <summary>绑定列表里的玩家头像：name 或 uuid 二选一，返回皮肤地址（前端裁成头）</summary>
    [HttpGet("avatar")]
    public async Task<IActionResult> Avatar([FromQuery] string? name, [FromQuery] string? uuid)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        var auth = rt.Settings.Current.Qq.Auth.ApiRoot ?? "";
        var id = (uuid ?? "").Trim().Replace("-", "");

        if (id.Length == 0 && !string.IsNullOrWhiteSpace(name))
        {
            var bound = rt.Bindings.ByMc(name!);
            id = (bound?.McUuid ?? "").Trim().Replace("-", "");
            if (id.Length == 0)
            {
                var r = await ProfileApi.LookupAsync(auth, name!, m => rt.Log("debug", m));
                if (r.missing) return Json(new { exists = false, skin = "", uuid = "" });
                id = (r.id ?? "").Replace("-", "");
            }
        }

        var skin = await ProfileApi.SkinUrlAsync(auth, id, m => rt.Log("debug", m));
        return Json(new { exists = !string.IsNullOrWhiteSpace(id), skin, uuid = id });
    }

    // ---------- 管理动作（白名单套命令，面板按钮用） ----------

    public class ActionRequest
    {
        public int InstanceId { get; set; }
        public string? Action { get; set; }
        public string? A { get; set; }
        public string? B { get; set; }
        public string? C { get; set; }
    }

    [HttpGet("actions")]
    public IActionResult Actions() => Json(AdminActions.Catalog.Select(x => new { key = x.Key, label = x.Label, group = x.Group }));

    [HttpPost("action")]
    public async Task<IActionResult> RunAction([FromBody] ActionRequest req)
    {
        var rt = Rt;
        var hub = MSLXPluginEntry.Instance?.Hub;
        if (rt == null || hub == null) return Fail("插件还没加载完");
        var action = (req?.Action ?? "").Trim();
        if (!AdminActions.Exists(action)) return Fail($"不认识的动作：{action}");
        if (req!.InstanceId <= 0) return Fail("先选一台服务器");
        if (!hub.IsRunning(req.InstanceId)) return Fail("这台服没在运行，先开服再操作");

        string cmd;
        try
        {
            cmd = AdminActions.Build(action, req.A, req.B, req.C);
        }
        catch (ArgumentException ex)
        {
            return Fail(ex.Message);
        }

        var r = await hub.SendCommandWithOutputAsync(req.InstanceId, cmd, AdminActions.WaitMs(action));
        if (!r.ok) return Fail("命令没发出去（控制台没接上？）");
        rt.Log("info", $"面板执行 /{cmd}（实例 {req.InstanceId}）");
        return Json(new { command = "/" + cmd, output = r.output, silent = r.timeout });
    }

    [HttpGet("bindings")]
    public IActionResult Bindings()
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        return Json(rt.Bindings.All().OrderByDescending(b => b.At).ToList());
    }

    [HttpPost("bindings/remove")]
    public IActionResult RemoveBinding([FromBody] JObject body)
    {
        var rt = Rt;
        if (rt == null) return Fail("插件还没加载完");
        var id = body["openId"]?.Value<string>() ?? "";
        if (id.Length == 0) return Fail("要给 openId");
        return Json(new { removed = rt.Bindings.Unbind(id) });
    }
}


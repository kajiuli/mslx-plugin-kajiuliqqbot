using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;
using MSLX.Plugin.KajiuliQqBot.Core;
using MSLX.SDK;
using MSLX.SDK.Interfaces;
using MSLX.SDK.IServices;

[assembly: ApplicationPart("mslx.plugin.kajiuliqqbot")]

namespace MSLX.Plugin.KajiuliQqBot;

public class MSLXPluginEntry : IPlugin
{
    public static MSLXPluginEntry Instance { get; private set; } = null!;

    public BotRuntime? Runtime { get; private set; }
    private ServerHub? _hub;
    private MessageRouter? _router;
    private Scheduler? _scheduler;

    /// <summary>给控制器用：执行管理动作、查在线玩家</summary>
    public ServerHub? Hub => _hub;
    private IServiceProvider? _sp;

    public string Id => "mslx-plugin-kajiuli-qqbot";
    public string Name => "Kajiuli QQ 机器人";
    public string Description => "把 QQ 官方机器人和 MSLX 的服务器接起来：群里 @ 它就能查状态、开服停服重启、执行命令、聊天互通，开服/停服/崩溃/玩家进出直接播报到群或频道。走 WebSocket 长连接，不需要公网 IP。";
    public string Version => "1.7.5";
    public string Icon => "icon.png";
    public string MinSDKVersion => "1.8.0";
    public string Developer => "kajiuli";
    public string AuthorUrl => "https://github.com/kajiuli";
    public string PluginUrl => "https://github.com/kajiuli/mslx-plugin-kajiuli-qqbot";

    public void OnPluginInitialize(IServiceProvider serviceProvider)
    {
        Instance = this;
        _sp = serviceProvider;
    }

    public void OnRegisterServices(IServiceCollection services)
    {
        // BotRuntime 需要插件数据目录，等 OnLoad 再建
    }

    public void OnLoad()
    {
        try
        {
            var pluginCfg = SDK.MSLX.Config.GetPluginConfig(Id);
            var dataDir = pluginCfg.GetDataPath();
            Runtime = new BotRuntime(dataDir, pluginCfg);
            Runtime.Log("info", $"Kajiuli QQ 机器人插件载入，数据目录：{dataDir}");

            if (!TryAttach()) StartAttachRetry();
        }
        catch (Exception ex)
        {
            SDK.MSLX.Logger.Error($"Kajiuli QQ 机器人插件初始化失败：{ex.Message}", ex);
        }
    }

    /// <summary>把 MSLX 的实例服务接到插件里；失败返回 false，稍后重试</summary>
    private bool TryAttach()
    {
        if (Runtime == null || _hub != null) return _hub != null;

        var life = _sp?.GetService(typeof(IInstanceLifecycleService)) as IInstanceLifecycleService;
        var console = _sp?.GetService(typeof(IInstanceConsoleService)) as IInstanceConsoleService;
        // 实例列表走 SDK 的静态 Bridge（DI 容器里不一定有 IServerConfigBridge）
        var servers = SDK.MSLX.Config.Servers;
        if (life == null || console == null)
        {
            Runtime.Log("warn", $"还拿不到 MSLX 的实例服务（lifecycle={life != null} console={console != null}），稍后重试");
            return false;
        }

        _hub = new ServerHub(Runtime, life, console, servers);
        _router = new MessageRouter(Runtime, _hub);

        Runtime.InitGateway((t, d) => _router.OnDispatchAsync(t, d));
        _hub.Attach();
        _hub.StartPolling();
        _scheduler ??= new Scheduler(Runtime, _hub);
        _scheduler.Start();

        var cfg = Runtime.Settings.Current;
        Runtime.Log("info", $"实例服务已接上，已配置实例 {cfg.Servers.Count} 个，事件位 {cfg.Qq.Intents}");

        if (!string.IsNullOrWhiteSpace(cfg.Qq.AppId) && !string.IsNullOrWhiteSpace(cfg.Qq.AppSecret))
        {
            Runtime.Gateway.Start();
        }
        else
        {
            Runtime.Log("warn", "还没填 AppID / AppSecret，去「QQ 机器人」页面填上再点「保存并连接」");
        }
        return true;
    }

    private Timer? _retryTimer;
    private int _retryCount;

    private void StartAttachRetry()
    {
        _retryTimer = new Timer(_ =>
        {
            try
            {
                _retryCount++;
                if (TryAttach() || _retryCount >= 12)
                {
                    _retryTimer?.Dispose();
                    _retryTimer = null;
                }
            }
            catch (Exception ex)
            {
                SDK.MSLX.Logger.Warn($"重试接实例服务失败：{ex.Message}");
            }
        }, null, 5000, 5000);
    }

    /// <summary>面板/接口触发一次重新挂载（拿配置时顺手试一下）</summary>
    public bool EnsureAttached() => TryAttach();

    public void OnUnload()
    {
        try
        {
            _scheduler?.Stop();
            _hub?.StopPolling();
            Runtime?.Gateway?.StopAsync().Wait(3000);
            Runtime?.Log("info", "Kajiuli QQ 机器人插件已卸载");
        }
        catch { }
    }

    public void OnRegisterEndpoints(IEndpointRouteBuilder endpoints)
    {
        // 状态和日志走 HTTP 轮询，够用
    }
}








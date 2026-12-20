using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using MSLX.SDK.Interfaces;
using Newtonsoft.Json.Linq;
using NSJson = Newtonsoft.Json;
using NSSer = Newtonsoft.Json.Serialization;

namespace MSLX.Plugin.KajiuliQqBot.Core;

/// <summary>面板里配的自定义命令：名字 → 游戏命令</summary>
public class CustomCommand
{
    public string Name { get; set; } = "";
    public string Cmd { get; set; } = "";
}

/// <summary>某台 MSLX 实例在 QQ 里的接法</summary>
public class ServerSection
{
    /// <summary>MSLX 实例 ID</summary>
    public int InstanceId { get; set; }
    /// <summary>在 QQ 里显示的名字，留空就用实例名</summary>
    public string Name { get; set; } = "";
    /// <summary>群 openid：群里 @机器人 聊天/命令都走这里，播报也发这里</summary>
    public string GroupOpenId { get; set; } = "";
    /// <summary>频道 ID：频道里 @机器人 聊天/命令，播报也发这里</summary>
    public string ChannelId { get; set; } = "";
    /// <summary>同步码：玩家在群/频道里发「同步码」能查到</summary>
    public string SyncCode { get; set; } = "";
    public bool ChatBridge { get; set; } = true;
    public bool AllowCmd { get; set; } = true;
    public int OfflineMinutes { get; set; } = 10;
    public int RestartWindow { get; set; } = 300;
    public ServerEvents Events { get; set; } = new();
    /// <summary>定时播报：每隔 Minutes 分钟往这个群/频道发一条 Text</summary>
    public BroadcastSection Broadcast { get; set; } = new();
    /// <summary>日志关键词告警：日志里出现这些词就播报</summary>
    public AlertSection Alert { get; set; } = new();
}

public class BroadcastSection
{
    public bool Enabled { get; set; }
    /// <summary>间隔分钟，最小 1</summary>
    public int Minutes { get; set; } = 30;
    /// <summary>播报内容，可用 {服名} {在线} {玩家} {时间}</summary>
    public string Text { get; set; } = "服务器 {服名} 正在运行，当前在线 {在线} 人：{玩家}";
}

public class AlertSection
{
    public bool Enabled { get; set; }
    /// <summary>命中任意一个词就播报（忽略大小写）</summary>
    public List<string> Keywords { get; set; } = new() { "Exception", "crash", "OutOfMemory", "Cannot keep up" };
    /// <summary>同一个关键词多少分钟内只播一次</summary>
    public int CooldownMinutes { get; set; } = 10;
}

public class ServerEvents
{
    public bool Open { get; set; }
    public bool Close { get; set; }
    public bool Restart { get; set; }
    public bool Offline { get; set; }
    public bool Recover { get; set; }
    public bool Join { get; set; }
    public bool Quit { get; set; }
    public bool Death { get; set; }
    public bool Count { get; set; }
}

public class QqSection
{
    /// <summary>机器人 AppID</summary>
    public string AppId { get; set; } = "";
    /// <summary>机器人 AppSecret</summary>
    public string AppSecret { get; set; } = "";
    /// <summary>服主 openid（逗号分隔，留空不锁权限）</summary>
    public List<string> OwnerOpenIds { get; set; } = new();
    /// <summary>事件订阅位（默认 群与单聊 + 频道@）</summary>
    public int Intents { get; set; } = 0;
    public List<CustomCommand> CustomCommands { get; set; } = new();
    public bool CustomOwnerOnly { get; set; } = true;
    /// <summary>回复里要不要带「来自某服」的前缀</summary>
    public bool ShowServerTag { get; set; } = true;
    public Dictionary<string, string> Roles { get; set; } = new();
    public Dictionary<string, string> PlanNames { get; set; } = new();
    public AuthSection Auth { get; set; } = new();
}

/// <summary>通行证（外置登录）查询，绑定前确认这名字注册过</summary>
public class AuthSection
{
    /// <summary>统一通行证（mc-user）的站点 ID，填这一个就够，两个地址由它推出来</summary>
    public string SiteId { get; set; } = "";
    /// <summary>查询根地址（自动生成，也可单独改）</summary>
    public string ApiRoot { get; set; } = "";
    /// <summary>注册页面地址（自动生成）</summary>
    public string RegisterUrl { get; set; } = "";

    public const string AuthPrefix = "https://auth.mc-user.com:233/";
    public const string LoginPrefix = "https://login.mc-user.com:233/";
}

public class BotConfig
{
    public QqSection Qq { get; set; } = new();
    public List<ServerSection> Servers { get; set; } = new();

    public ServerSection? FindServer(int instanceId) => Servers.FirstOrDefault(s => s.InstanceId == instanceId);

    /// <summary>这个群/频道属于哪台服（群优先，其次频道）</summary>
    public ServerSection? ServerOfGroup(string groupOpenId)
    {
        if (string.IsNullOrWhiteSpace(groupOpenId)) return null;
        return Servers.FirstOrDefault(s => !string.IsNullOrEmpty(s.GroupOpenId) && s.GroupOpenId == groupOpenId);
    }

    public ServerSection? ServerOfChannel(string channelId)
    {
        if (string.IsNullOrWhiteSpace(channelId)) return null;
        return Servers.FirstOrDefault(s => !string.IsNullOrEmpty(s.ChannelId) && s.ChannelId == channelId);
    }

    public ServerSection? ServerOfTarget(string? groupOpenId, string? channelId)
        => ServerOfGroup(groupOpenId ?? "") ?? ServerOfChannel(channelId ?? "");
}

/// <summary>
/// 配置存储：以 MSLX 面板里的「插件配置」为准（插件管理 → 配置），
/// 同时镜像一份到插件数据目录的 config.json，方便直接看。
/// </summary>
public class SettingsStore
{
    private static readonly NSJson.JsonSerializerSettings Js = new()
    {
        ContractResolver = new NSSer.CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NSJson.NullValueHandling.Ignore,
        Formatting = NSJson.Formatting.Indented
    };

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    private readonly string _path;
    private readonly object _lock = new();
    private readonly IPluginConfigBridge? _bridge;
    private BotConfig _cfg = new();

    /// <summary>配置从哪来的：panel = MSLX 插件配置，data = 数据目录里的镜像文件</summary>
    public string Source { get; private set; } = "data";

    public SettingsStore(string dataDir, IPluginConfigBridge? bridge = null)
    {
        _path = Path.Combine(dataDir, "config.json");
        _bridge = bridge;
        Load();
    }

    public string FilePath => _path;

    public BotConfig Current
    {
        get { lock (_lock) return _cfg; }
    }

    public void Load()
    {
        lock (_lock)
        {
            var loaded = false;
            Source = "data";

            // 1. 面板里的插件配置优先
            if (_bridge != null)
            {
                try
                {
                    var jo = _bridge.ReadConfig();
                    if (jo != null && jo.HasValues)
                    {
                        _cfg = jo.ToObject<BotConfig>(NSJson.JsonSerializer.Create(Js)) ?? new BotConfig();
                        Source = "panel";
                        loaded = true;
                    }
                }
                catch (Exception ex)
                {
                    SDK.MSLX.Logger.Warn($"读取面板插件配置失败，改用数据目录：{ex.Message}");
                }
            }

            // 2. 退回到数据目录里的镜像
            if (!loaded)
            {
                try
                {
                    if (File.Exists(_path))
                    {
                        var text = File.ReadAllText(_path);
                        if (!string.IsNullOrWhiteSpace(text))
                            _cfg = JsonSerializer.Deserialize<BotConfig>(text, Json) ?? new BotConfig();
                    }
                }
                catch (Exception ex)
                {
                    SDK.MSLX.Logger.Warn($"读取插件配置失败，先用默认值：{ex.Message}");
                    _cfg = new BotConfig();
                }
            }

            Normalize(_cfg);
        }
    }

    public void Save(BotConfig cfg)
    {
        lock (_lock)
        {
            Normalize(cfg);
            _cfg = cfg;

            // 写回面板的插件配置
            if (_bridge != null)
            {
                try
                {
                    _bridge.WriteConfig(JObject.FromObject(cfg, NSJson.JsonSerializer.Create(Js)));
                    Source = "panel";
                }
                catch (Exception ex)
                {
                    SDK.MSLX.Logger.Warn($"写面板插件配置失败，只写了数据目录：{ex.Message}");
                }
            }

            // 镜像一份，方便排查
            try
            {
                var tmp = _path + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(cfg, Json));
                if (File.Exists(_path)) File.Delete(_path);
                File.Move(tmp, _path);
            }
            catch (Exception ex)
            {
                SDK.MSLX.Logger.Warn($"写本地配置副本失败：{ex.Message}");
            }
        }
    }

    public void Save() => Save(Current);

    private static void Normalize(BotConfig cfg)
    {
        cfg.Qq ??= new QqSection();
        cfg.Qq.OwnerOpenIds ??= new List<string>();
        cfg.Qq.CustomCommands ??= new List<CustomCommand>();
        cfg.Qq.Roles ??= new Dictionary<string, string>();
        cfg.Qq.PlanNames ??= new Dictionary<string, string>();
        cfg.Qq.Auth ??= new AuthSection();
        // 只填站点 ID 时，自动拼出查询与注册地址（前缀固定，ID 那段不能少）
        var site = (cfg.Qq.Auth.SiteId ?? "").Trim().Trim('/');
        if (site.Length == 0)
        {
            // 老配置只填了完整地址：把 ID 反解出来，之后就能只改 ID
            var root = (cfg.Qq.Auth.ApiRoot ?? "").Trim().TrimEnd('/');
            var marker = "mc-user.com:233/";
            var at = root.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (at >= 0)
            {
                var tail = root[(at + marker.Length)..].Split('/')[0];
                if (tail.Length > 0) site = tail;
            }
        }
        cfg.Qq.Auth.SiteId = site;
        if (site.Length > 0)
        {
            cfg.Qq.Auth.ApiRoot = AuthSection.AuthPrefix + site;
            cfg.Qq.Auth.RegisterUrl = AuthSection.LoginPrefix + site + "/register";
        }
        cfg.Servers ??= new List<ServerSection>();
        cfg.Qq.AppId = (cfg.Qq.AppId ?? "").Trim();
        cfg.Qq.AppSecret = (cfg.Qq.AppSecret ?? "").Trim();
        cfg.Qq.OwnerOpenIds = cfg.Qq.OwnerOpenIds.Select(x => (x ?? "").Trim()).Where(x => x.Length > 0).Distinct().ToList();
        if (cfg.Qq.Intents <= 0) cfg.Qq.Intents = DefaultIntents;
        foreach (var s in cfg.Servers)
        {
            s.Events ??= new ServerEvents();
            s.SyncCode ??= "";
            s.Name ??= "";
            s.GroupOpenId = (s.GroupOpenId ?? "").Trim();
            s.ChannelId = (s.ChannelId ?? "").Trim();
            if (s.OfflineMinutes <= 0) s.OfflineMinutes = 10;
            if (s.RestartWindow <= 0) s.RestartWindow = 300;
        }
        // 同一个实例只留一条，同一个群/频道不给两台服抢
        var seen = new HashSet<int>();
        cfg.Servers = cfg.Servers.Where(s => seen.Add(s.InstanceId)).ToList();
    }

    /// <summary>群与单聊事件 (1&lt;&lt;25) + 频道 @ 消息 (1&lt;&lt;30)</summary>
    public const int DefaultIntents = (1 << 25) | (1 << 30);
}


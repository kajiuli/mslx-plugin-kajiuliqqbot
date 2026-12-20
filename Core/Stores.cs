using System.Text.Encodings.Web;
using System.Text.Json;

namespace MSLX.Plugin.KajiuliQqBot.Core;

public class Binding
{
    /// <summary>用户的 openid（群里的 member_openid 或单聊的 user_openid）</summary>
    public string OpenId { get; set; } = "";
    public string UnionOpenId { get; set; } = "";
    public string QqName { get; set; } = "";
    public string Mc { get; set; } = "";
    public string McUuid { get; set; } = "";
    public long At { get; set; }
}

/// <summary>QQ 账号 ↔ 游戏名 绑定（data/bindings.json）</summary>
public class BindStore
{
    private readonly string _path;
    private readonly object _lock = new();
    private List<Binding> _list = new();

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public BindStore(string dataDir)
    {
        _path = Path.Combine(dataDir, "bindings.json");
        try
        {
            if (File.Exists(_path))
                _list = JsonSerializer.Deserialize<List<Binding>>(File.ReadAllText(_path), Json) ?? new List<Binding>();
        }
        catch { _list = new List<Binding>(); }
    }

    private void Flush()
    {
        try
        {
            var tmp = _path + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(_list, Json));
            if (File.Exists(_path)) File.Delete(_path);
            File.Move(tmp, _path);
        }
        catch (Exception ex)
        {
            SDK.MSLX.Logger.Warn($"保存绑定失败：{ex.Message}");
        }
    }

    public List<Binding> All()
    {
        lock (_lock) return _list.ToList();
    }

    public Binding? ByOpenId(string openId)
    {
        lock (_lock) return _list.FirstOrDefault(b => b.OpenId == openId || (b.UnionOpenId.Length > 0 && b.UnionOpenId == openId));
    }

    public Binding? ByMc(string mc)
    {
        var key = (mc ?? "").ToLowerInvariant();
        lock (_lock) return _list.FirstOrDefault(b => b.Mc.ToLowerInvariant() == key);
    }

    /// <summary>一个 QQ 只绑一个玩家，一个玩家也只被一个 QQ 绑（后绑覆盖先绑）</summary>
    public Binding Bind(string openId, string qqName, string mc, string mcUuid = "", string unionOpenId = "")
    {
        lock (_lock)
        {
            _list.RemoveAll(b => b.OpenId == openId || b.Mc.Equals(mc, StringComparison.OrdinalIgnoreCase));
            var rec = new Binding
            {
                OpenId = openId,
                UnionOpenId = unionOpenId ?? "",
                QqName = qqName ?? "",
                Mc = mc,
                McUuid = mcUuid ?? "",
                At = DateTimeOffset.Now.ToUnixTimeMilliseconds()
            };
            _list.Add(rec);
            Flush();
            return rec;
        }
    }

    public bool Unbind(string openId)
    {
        lock (_lock)
        {
            var n = _list.RemoveAll(b => b.OpenId == openId);
            if (n > 0) Flush();
            return n > 0;
        }
    }
}

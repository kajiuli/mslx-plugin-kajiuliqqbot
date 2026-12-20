using System.Net.WebSockets;
using System.Text;
using Newtonsoft.Json.Linq;

namespace MSLX.Plugin.KajiuliQqBot.Core;

/// <summary>
/// QQ 机器人 WebSocket 网关（长连接，不需要公网回调地址）。
/// op 10 Hello / 2 Identify / 1 心跳 / 11 ACK / 0 Dispatch / 6 Resume / 7 要求重连 / 9 会话失效。
/// </summary>
public class QqGateway
{
    private readonly QqApi _api;
    private readonly Func<string, JObject, Task> _onDispatch;
    private readonly Action<string, string> _onStatus;

    private CancellationTokenSource? _cts;
    private Task? _runTask;
    private ClientWebSocket? _ws;
    private readonly object _gate = new();

    private string _sessionId = "";
    private int _lastSeq;
    private int _hbInterval = 30000;
    private long _lastAck;

    public string Status { get; private set; } = "off";
    public string LastError { get; private set; } = "";
    public string SelfId { get; private set; } = "";
    public string SelfName { get; private set; } = "";
    public int Intents { get; set; }
    public string ShardInfo { get; private set; } = "";

    public QqGateway(QqApi api, Func<string, JObject, Task> onDispatch, Action<string, string> onStatus, int intents)
    {
        _api = api;
        _onDispatch = onDispatch;
        _onStatus = onStatus;
        Intents = intents;
    }

    public bool IsRunning => _runTask is { IsCompleted: false };

    private void SetStatus(string status, string extra = "")
    {
        Status = status;
        if (status == "error") LastError = extra;
        if (status == "online") LastError = "";
        _onStatus(status, extra);
    }

    public void Start()
    {
        lock (_gate)
        {
            if (IsRunning) return;
            _cts = new CancellationTokenSource();
            _runTask = Task.Run(() => RunAsync(_cts.Token));
        }
    }

    public async Task StopAsync()
    {
        CancellationTokenSource? cts;
        Task? task;
        lock (_gate)
        {
            cts = _cts;
            task = _runTask;
            _cts = null;
            _runTask = null;
        }
        try { cts?.Cancel(); } catch { }
        try { _ws?.Abort(); } catch { }
        if (task != null) { try { await Task.WhenAny(task, Task.Delay(3000)); } catch { } }
        cts?.Dispose();
        _sessionId = "";
        _lastSeq = 0;
        SetStatus("off");
    }

    /// <summary>只重连一次，用于换了 AppID/AppSecret 后立刻生效</summary>
    public void ResetSession()
    {
        _sessionId = "";
        _lastSeq = 0;
    }

    private async Task RunAsync(CancellationToken ct)
    {
        var retry = 0;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                SetStatus("connecting");
                await ConnectOnceAsync(ct);
                retry = 0;
            }
            catch (OperationCanceledException) { break; }
            catch (BrokenException be)
            {
                SetStatus("error", be.Message);
                SDK.MSLX.Logger.Warn($"QQ 网关：{be.Message}");
                // 配置类错误不狂刷，等 30 秒再看
                try { await Task.Delay(30000, ct); } catch { break; }
                continue;
            }
            catch (Exception ex)
            {
                SetStatus("error", ex.Message);
                SDK.MSLX.Logger.Warn($"QQ 网关断开：{ex.Message}");
            }
            if (ct.IsCancellationRequested) break;
            var wait = Math.Min(3000 * Math.Pow(1.6, retry++), 30000);
            try { await Task.Delay((int)wait, ct); } catch { break; }
        }
        SetStatus("off");
    }

    private class BrokenException : Exception
    {
        public BrokenException(string msg) : base(msg) { }
    }

    private async Task ConnectOnceAsync(CancellationToken ct)
    {
        var url = await _api.GatewayUrlAsync();
        if (string.IsNullOrWhiteSpace(url)) throw new Exception("网关没有返回连接地址");

        using var ws = new ClientWebSocket();
        _ws = ws;
        using var connCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        connCts.CancelAfter(TimeSpan.FromSeconds(20));
        await ws.ConnectAsync(new Uri(url), connCts.Token);

        // 先等 Hello
        var hello = await ReceiveAsync(ws, ct);
        if (hello == null) throw new Exception("连上网关但没收到 Hello");
        var op = hello["op"]?.Value<int>() ?? -1;
        if (op != 10) throw new Exception($"网关第一帧不是 Hello（op={op}）");
        _hbInterval = hello["d"]?["heartbeat_interval"]?.Value<int>() ?? 30000;
        if (_hbInterval < 1000) _hbInterval = 30000;

        // 鉴权：有 session 就 Resume，没有就 Identify
        var token = "QQBot " + await _api.TokenAsync();
        if (!string.IsNullOrEmpty(_sessionId))
        {
            await SendAsync(ws, new
            {
                op = 6,
                d = new { token, session_id = _sessionId, seq = _lastSeq }
            }, ct);
            SDK.MSLX.Logger.Info($"QQ 网关尝试恢复会话 seq={_lastSeq}");
        }
        else
        {
            var bits = Intents > 0 ? Intents : SettingsStore.DefaultIntents;
            await SendAsync(ws, new
            {
                op = 2,
                d = new
                {
                    token,
                    intents = bits,
                    shard = new[] { 0, 1 },
                    properties = new { os = "windows", browser = "mslx", device = "mslx" }
                }
            }, ct);
            SDK.MSLX.Logger.Info($"QQ 网关已发送鉴权（intents={bits}）");
        }

        using var hbCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _lastAck = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        _ = Task.Run(() => HeartbeatLoopAsync(ws, hbCts.Token), CancellationToken.None);

        var firstReady = true;
        while (!ct.IsCancellationRequested && ws.State == WebSocketState.Open)
        {
            var msg = await ReceiveAsync(ws, ct);
            if (msg == null)
            {
                if (ws.State == WebSocketState.Open) continue;
                break;
            }
            var opCode = msg["op"]?.Value<int>() ?? -1;

            switch (opCode)
            {
                case 0:
                {
                    var s = msg["s"]?.Value<int>();
                    if (s.HasValue) _lastSeq = s.Value;
                    var t = msg["t"]?.Value<string>() ?? "";
                    var d = msg["d"] as JObject ?? new JObject();
                    if (t == "READY")
                    {
                        _sessionId = d["session_id"]?.Value<string>() ?? "";
                        SelfId = d["user"]?["id"]?.Value<string>() ?? "";
                        SelfName = d["user"]?["username"]?.Value<string>() ?? "";
                        var shard = d["shard"] as JArray;
                        ShardInfo = shard != null && shard.Count == 2 ? $"[{shard[0]},{shard[1]}]" : "";
                        SetStatus("online");
                        SDK.MSLX.Logger.Info($"QQ 机器人已上线：{SelfName}（{SelfId}）");
                    }
                    else if (t == "RESUMED")
                    {
                        SetStatus("online");
                        SDK.MSLX.Logger.Info("QQ 网关会话已恢复");
                    }
                    else if (!string.IsNullOrEmpty(t))
                    {
                        try { await _onDispatch(t, d); }
                        catch (Exception ex) { SDK.MSLX.Logger.Error($"QQ 事件 {t} 处理异常：{ex.Message}", ex); }
                    }
                    firstReady = false;
                    break;
                }
                case 11:
                    _lastAck = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                    break;
                case 7:
                    throw new Exception("平台要求重连");
                case 9:
                    _sessionId = "";
                    _lastSeq = 0;
                    throw new Exception("会话失效，重新鉴权");
                case 2:
                case 6:
                    // 鉴权/恢复失败
                    throw new BrokenException($"鉴权失败：{msg["d"]?.ToString(Newtonsoft.Json.Formatting.None) ?? "无返回"}，检查 AppID / AppSecret / 事件权限");
            }
        }

        if (firstReady && _sessionId.Length == 0)
            throw new BrokenException("网关连上但没拿到 READY，检查机器人是不是还没上线/没配沙箱");
    }

    private async Task HeartbeatLoopAsync(ClientWebSocket ws, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && ws.State == WebSocketState.Open)
        {
            try { await Task.Delay(_hbInterval, ct); } catch { return; }
            try
            {
                await SendRawAsync(ws, $"{{\"op\":1,\"d\":{(_lastSeq > 0 ? _lastSeq.ToString() : "null")}}}", ct);
                // 连着两次没 ACK 就当掉线了
                if (DateTimeOffset.Now.ToUnixTimeMilliseconds() - _lastAck > _hbInterval * 2 + 5000)
                {
                    try { ws.Abort(); } catch { }
                    return;
                }
            }
            catch
            {
                try { ws.Abort(); } catch { }
                return;
            }
        }
    }

    private static async Task SendAsync(ClientWebSocket ws, object payload, CancellationToken ct)
        => await SendRawAsync(ws, Newtonsoft.Json.JsonConvert.SerializeObject(payload), ct);

    private static async Task SendRawAsync(ClientWebSocket ws, string json, CancellationToken ct)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, ct);
    }

    private static async Task<JObject?> ReceiveAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[32 * 1024];
        using var ms = new MemoryStream();
        WebSocketReceiveResult result;
        do
        {
            result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                CloseInfo = $"连接被关闭：{result.CloseStatus} {result.CloseStatusDescription}";
                return null;
            }
            ms.Write(buffer, 0, result.Count);
        } while (!result.EndOfMessage);

        var text = Encoding.UTF8.GetString(ms.ToArray());
        if (string.IsNullOrWhiteSpace(text)) return null;
        try { return JObject.Parse(text); }
        catch { return null; }
    }

    public static string CloseInfo { get; private set; } = "";
}

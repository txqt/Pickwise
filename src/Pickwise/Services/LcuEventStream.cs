using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Pickwise.Services;

/// <summary>
/// Subscribes to the League Client's OnJsonApiEvent websocket and wakes the
/// snapshot poll early. Polling stays active as the fallback.
/// </summary>
public sealed class LcuEventStream : IDisposable
{
    public const string SubscribeAll = "[5,\"OnJsonApiEvent\"]";

    private readonly LocalDiagnosticLog _log;
    private readonly Action _onEvent;
    private readonly CancellationTokenSource _cts = new();
    private Task? _loop;

    public LcuEventStream(LocalDiagnosticLog log, Action onEvent)
    {
        _log = log;
        _onEvent = onEvent;
    }

    public void Start() => _loop ??= Task.Run(() => RunAsync(_cts.Token));

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (LcuConnection.Locate() is not { } connection)
            {
                await DelayAsync(cancellationToken);
                continue;
            }

            using var socket = new ClientWebSocket();
            socket.Options.RemoteCertificateValidationCallback = (_, _, _, _) => true;
            try
            {
                socket.Options.SetRequestHeader("Authorization", connection.Authorization.ToString());
                await socket.ConnectAsync(WebSocketUri(connection), cancellationToken);
                await socket.SendAsync(Encoding.UTF8.GetBytes(SubscribeAll), WebSocketMessageType.Text, true, cancellationToken);
                await ReceiveAsync(socket, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception) when (exception is WebSocketException or HttpRequestException or IOException)
            {
                _log.Info("LCU event stream unavailable; polling stays active");
            }
            catch (Exception exception)
            {
                _log.Error("LCU event stream failed", exception);
            }

            await DelayAsync(cancellationToken);
        }
    }

    private async Task ReceiveAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        var buffer = new byte[16 * 1024];
        var message = new StringBuilder();
        while (socket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            var result = await socket.ReceiveAsync(buffer, cancellationToken);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                return;
            }

            message.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
            if (!result.EndOfMessage)
            {
                continue;
            }

            var text = message.ToString();
            message.Clear();
            if (IsLcuEvent(text))
            {
                _onEvent();
            }
        }
    }

    public static bool IsLcuEvent(string message)
    {
        try
        {
            using var document = JsonDocument.Parse(message);
            return document.RootElement.ValueKind == JsonValueKind.Array
                && document.RootElement.GetArrayLength() >= 3
                && document.RootElement[0].ValueKind == JsonValueKind.Number
                && document.RootElement[0].GetInt32() == 8
                && document.RootElement[1].ValueKind == JsonValueKind.String
                && document.RootElement[1].GetString() == "OnJsonApiEvent";
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static Uri WebSocketUri(LcuConnection connection) =>
        new UriBuilder(connection.BaseUri) { Scheme = "wss", Path = "/" }.Uri;

    private static async Task DelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}

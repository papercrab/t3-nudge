using System.ComponentModel;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace T3Nudge;

/// <summary>
/// Sends "Approve" or "Decline" through T3 Code itself. T3's own command-line tool issues a permission
/// that can only operate threads and ends after two minutes. It is never saved.
/// </summary>
internal static class T3Responder
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    /// <summary>Returns null when T3 accepted the answer, or a short reason it did not.</summary>
    public static async Task<string?> AnswerAsync(PendingRequest request, bool approve)
    {
        using var timeout = new CancellationTokenSource(Timeout);
        try
        {
            if (ReadServer() is not { } server)
            {
                return "T3 Code is not running.";
            }

            if (await IssueTokenAsync(timeout.Token) is not { } token)
            {
                return "T3 Code did not allow it.";
            }

            return await RespondAsync(server, token, request, approve, timeout.Token);
        }
        catch (OperationCanceledException)
        {
            return "T3 Code did not answer in time.";
        }
        catch (Exception e) when (e is IOException or JsonException or WebSocketException or Win32Exception
            or InvalidOperationException or KeyNotFoundException or UnauthorizedAccessException)
        {
            return "Could not reach T3 Code.";
        }
    }

    // T3 writes where it is listening. Only this computer is accepted.
    private static Uri? ReadServer()
    {
        var path = Path.Combine(PendingRequestReader.T3Home, "userdata", "server-runtime.json");
        if (!File.Exists(path))
        {
            return null;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return Uri.TryCreate(document.RootElement.GetProperty("origin").GetString(), UriKind.Absolute, out var origin)
            && origin is { IsLoopback: true, Scheme: "http" }
                ? origin
                : null;
    }

    private static async Task<string?> IssueTokenAsync(CancellationToken cancel)
    {
        string[] places =
        [
            Path.Combine(PendingRequestReader.T3Home, "bin"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".t3", "bin"),
        ];
        if (Command.Find("t3", places) is not { } t3)
        {
            return null;
        }

        var result = await Command.RunAsync(
            t3,
            ["auth", "session", "issue", "--scope", "orchestration:operate", "--ttl", "2m", "--label", "T3 Nudge", "--token-only"],
            "",
            start => start.Environment["T3CODE_HOME"] = PendingRequestReader.T3Home,
            cancel);
        var token = result.Output.Trim();
        return result.ExitCode == 0 && token.Length > 0 && !token.Any(char.IsWhiteSpace) ? token : null;
    }

    private static async Task<string?> RespondAsync(Uri server, string token, PendingRequest request, bool approve, CancellationToken cancel)
    {
        using var socket = new ClientWebSocket();
        socket.Options.Proxy = null;
        socket.Options.SetRequestHeader("Authorization", $"Bearer {token}");
        var address = new UriBuilder(server) { Scheme = "ws", Path = "/ws", Query = "orchestrationProtocol=2" }.Uri;
        await socket.ConnectAsync(address, cancel);

        var message = JsonSerializer.SerializeToUtf8Bytes(new
        {
            _tag = "Request",
            id = "1",
            tag = "orchestration.dispatchCommand",
            payload = new
            {
                type = "runtime-request.respond",
                commandId = $"t3-nudge-{Guid.NewGuid()}",
                threadId = request.ThreadId,
                requestId = request.Id,
                decision = approve ? "accept" : "decline",
            },
            headers = Array.Empty<object>(),
        });
        await socket.SendAsync(message, WebSocketMessageType.Text, true, cancel);

        while (await ReceiveAsync(socket, cancel) is { } reply)
        {
            using var document = JsonDocument.Parse(reply);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("_tag", out var tag)
                && tag.GetString() is "Exit" or "Defect")
            {
                var accepted = root.TryGetProperty("exit", out var exit) && exit.GetProperty("_tag").GetString() == "Success";
                return accepted ? null : "T3 Code did not accept it.";
            }
        }

        return "T3 Code closed the connection.";
    }

    private static async Task<string?> ReceiveAsync(ClientWebSocket socket, CancellationToken cancel)
    {
        var buffer = new byte[16 * 1024];
        using var message = new MemoryStream();
        while (true)
        {
            var part = await socket.ReceiveAsync(buffer, cancel);
            if (part.MessageType == WebSocketMessageType.Close)
            {
                return null;
            }

            message.Write(buffer, 0, part.Count);
            if (part.EndOfMessage)
            {
                return Encoding.UTF8.GetString(message.GetBuffer(), 0, (int)message.Length);
            }
        }
    }
}

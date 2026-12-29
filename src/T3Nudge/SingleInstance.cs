using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace T3Nudge;

/// <summary>Lets a second launch ask the running copy to open its window.</summary>
internal static class SingleInstance
{
    private const int AnyProcess = -1;

    private static string PipeName => $"T3Nudge-{Environment.UserName}{(Settings.IsTestCopy ? "-test" : "")}";

    /// <summary>Calls <paramref name="opened"/> on a background thread each time the app is launched again.</summary>
    public static async Task ListenAsync(Action opened)
    {
        while (true)
        {
            try
            {
                await using var server = new NamedPipeServerStream(
                    PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await server.WaitForConnectionAsync().ConfigureAwait(false);
                opened();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                await Task.Delay(1000).ConfigureAwait(false);
            }
        }
    }

    /// <summary>Returns false if the running copy did not answer.</summary>
    public static bool AskRunningCopyToOpen()
    {
        if (OperatingSystem.IsWindows())
        {
            // Without this, Windows keeps the other process's window in the background.
            _ = AllowSetForegroundWindow(AnyProcess);
        }

        try
        {
            using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out, PipeOptions.CurrentUserOnly);
            client.Connect(3000);
            return true;
        }
        catch (Exception e) when (e is IOException or TimeoutException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    [DllImport("user32")]
    private static extern bool AllowSetForegroundWindow(int processId);
}

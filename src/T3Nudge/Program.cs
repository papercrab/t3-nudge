using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;

namespace T3Nudge;

internal static class Program
{
    public static string DatabasePath { get; private set; } = PendingRequestReader.DefaultDatabasePath;

    public static bool ShowDemo { get; private set; }

    /// <summary>True when started at sign-in, where a window would be in the way.</summary>
    public static bool InBackground { get; private set; }

    [STAThread]
    private static int Main(string[] args)
    {
        var check = false;
        var json = false;
        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "check":
                    check = true;
                    break;
                case "--json":
                    json = true;
                    break;
                case "--demo":
                    ShowDemo = true;
                    break;
                case "--background":
                    InBackground = true;
                    break;
                case "--db" when i + 1 < args.Length:
                    DatabasePath = args[++i];
                    break;
                default:
                    Console.Error.WriteLine("Usage: T3Nudge [check] [--json] [--demo] [--background] [--db <path>]");
                    return 2;
            }
        }

        if (json && !check)
        {
            Console.Error.WriteLine("--json requires check");
            return 2;
        }

        if (check)
        {
            return Check(json);
        }

        using var instance = AcquireInstanceLock();
        if (instance is null)
        {
            if (!InBackground && !SingleInstance.AskRunningCopyToOpen())
            {
                TellAlreadyRunning();
            }

            return 0;
        }

        return BuildAvaloniaApp().StartWithClassicDesktopLifetime([], ShutdownMode.OnExplicitShutdown);
    }

    private static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new X11PlatformOptions { WmClass = "t3-nudge" })
            .WithInterFont();

    private static int Check(bool json)
    {
        try
        {
            var pending = PendingRequestReader.Read(DatabasePath);
            if (json)
            {
                Console.WriteLine(JsonSerializer.Serialize(pending.Select(request => new
                {
                    request.Id,
                    request.Title,
                    request.Kind,
                    request.Body,
                    request.CanApprove,
                })));
            }
            else
            {
                Console.WriteLine($"{pending.Count} pending");
            }

            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Could not read {DatabasePath}: {e.Message}");
            return 1;
        }
    }

    private static void TellAlreadyRunning()
    {
        const string message = "T3 Nudge is already running. Look for its icon near the clock, or in the top bar on Ubuntu.";
        if (OperatingSystem.IsWindows())
        {
            _ = MessageBox(IntPtr.Zero, message, "T3 Nudge", 0x40);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo("notify-send")
            {
                ArgumentList = { "T3 Nudge", message },
                UseShellExecute = false,
            })?.Dispose();
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Console.Error.WriteLine(message);
        }
    }

    // A lock file rather than a named mutex: on Linux, a mutex is scoped either to
    // one terminal session or to every user on the machine, and neither is right.
    private static FileStream? AcquireInstanceLock()
    {
        var path = Path.Combine(Settings.Directory, "instance.lock");
        try
        {
            return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
        {
            return null;
        }
    }

    [DllImport("user32", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(IntPtr window, string text, string caption, uint type);
}

using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia;

namespace T3Nudge.Platform;

internal sealed class WindowsDesktop : IDesktop
{
    private const int RestoreWindow = 9;

    public bool IsT3Focused()
    {
        _ = GetWindowThreadProcessId(GetForegroundWindow(), out var processId);
        try
        {
            using var process = Process.GetProcessById(processId);
            return IsT3(process);
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException)
        {
            return false; // The process exited while we inspected it.
        }
    }

    public void ShowT3()
    {
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    var window = IsT3(process) ? process.MainWindowHandle : IntPtr.Zero;
                    if (window == IntPtr.Zero)
                    {
                        continue;
                    }

                    Raise(window);
                    return;
                }
                catch (InvalidOperationException)
                {
                    // The process exited while we inspected it.
                }
            }
        }

        TryLaunchT3();
    }

    public PixelPoint? CursorPosition() =>
        GetCursorPos(out var point) ? new PixelPoint(point.X, point.Y) : null;

    private static void Raise(IntPtr window)
    {
        var foreground = GetForegroundWindow();
        var thisThread = GetCurrentThreadId();
        var targetThread = GetWindowThreadProcessId(window, out _);
        var foregroundThread = foreground == IntPtr.Zero ? 0 : GetWindowThreadProcessId(foreground, out _);
        if (foregroundThread != 0)
        {
            AttachThreadInput(thisThread, foregroundThread, true);
        }

        if (targetThread != 0)
        {
            AttachThreadInput(thisThread, targetThread, true);
        }

        BringWindowToTop(window);
        // Restoring a maximized window would shrink it, so only undo a minimize.
        if (IsIconic(window))
        {
            ShowWindow(window, RestoreWindow);
        }

        SetForegroundWindow(window);

        if (targetThread != 0)
        {
            AttachThreadInput(thisThread, targetThread, false);
        }

        if (foregroundThread != 0)
        {
            AttachThreadInput(thisThread, foregroundThread, false);
        }
    }

    private static void TryLaunchT3()
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "t3code", "T3 Code (Beta).exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "t3code", "T3 Code.exe"),
        };
        foreach (var path in candidates)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })?.Dispose();
            }
            catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
            }

            return;
        }
    }

    private static bool IsT3(Process process) =>
        process.ProcessName.StartsWith("T3 Code", StringComparison.OrdinalIgnoreCase);

    [DllImport("user32")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out int processId);

    [DllImport("user32")]
    private static extern bool IsIconic(IntPtr window);

    [DllImport("user32")]
    private static extern bool SetForegroundWindow(IntPtr window);

    [DllImport("user32")]
    private static extern bool ShowWindow(IntPtr window, int mode);

    [DllImport("user32")]
    private static extern bool BringWindowToTop(IntPtr window);

    [DllImport("user32")]
    private static extern bool AttachThreadInput(uint from, uint to, bool attach);

    [DllImport("kernel32")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32")]
    private static extern bool GetCursorPos(out Point point);

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }
}

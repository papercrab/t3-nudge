using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Avalonia;

namespace T3Nudge.Platform;

/// <summary>
/// Finds the T3 Code window through X11 window-manager hints. Wayland does not let
/// one app see another's windows, so there T3 is only visible if it runs under
/// XWayland. Otherwise focus is reported as false and T3 is raised by launching it.
/// </summary>
internal sealed class LinuxDesktop : IDesktop
{
    private const string T3DesktopEntry = "com.t3tools.T3Code";
    private const int ClientMessage = 33;
    private const int SubstructureMask = (1 << 19) | (1 << 20);
    private const int SourceIsPager = 2;

    private readonly IntPtr _display = XOpenDisplay(IntPtr.Zero);

    public bool IsT3Focused() =>
        _display != IntPtr.Zero
        && Windows("_NET_ACTIVE_WINDOW") is [var active, ..]
        && IsT3(active);

    public void ShowT3()
    {
        if (_display != IntPtr.Zero)
        {
            foreach (var window in Windows("_NET_CLIENT_LIST"))
            {
                if (IsT3(window))
                {
                    Activate(window);
                    return;
                }
            }
        }

        // T3 is single-instance: a second launch makes the running one show its window.
        try
        {
            var start = new ProcessStartInfo("gtk-launch") { UseShellExecute = false };
            start.ArgumentList.Add(T3DesktopEntry);
            Process.Start(start)?.Dispose();
        }
        catch (Win32Exception)
        {
            Console.Error.WriteLine("gtk-launch was not found, so T3 Code could not be opened.");
        }
    }

    public PixelPoint? CursorPosition()
    {
        if (_display == IntPtr.Zero)
        {
            return null;
        }

        var root = XDefaultRootWindow(_display);
        return XQueryPointer(_display, root, out _, out _, out var x, out var y, out _, out _, out _) != 0
            ? new PixelPoint(x, y)
            : null;
    }

    // WM_CLASS varies by package ("com.t3tools.T3Code", "t3code", "T3 Code (Beta)").
    private bool IsT3(IntPtr window)
    {
        var bytes = Property(window, "WM_CLASS", (data, count) =>
        {
            var buffer = new byte[count];
            Marshal.Copy(data, buffer, 0, count);
            return buffer;
        });
        var name = Encoding.Latin1.GetString(bytes).Where(char.IsLetterOrDigit).ToArray();
        return new string(name).Contains("t3code", StringComparison.OrdinalIgnoreCase);
    }

    private IntPtr[] Windows(string property) =>
        Property(XDefaultRootWindow(_display), property, (data, count) =>
        {
            var windows = new IntPtr[count];
            Marshal.Copy(data, windows, 0, count);
            return windows.Where(window => window != IntPtr.Zero).ToArray();
        });

    private T[] Property<T>(IntPtr window, string name, Func<IntPtr, int, T[]> read)
    {
        var status = XGetWindowProperty(
            _display, window, XInternAtom(_display, name, false), 0, 4096, false, 0,
            out _, out _, out var count, out _, out var data);
        if (data == IntPtr.Zero)
        {
            return [];
        }

        try
        {
            return status == 0 ? read(data, (int)count) : [];
        }
        finally
        {
            _ = XFree(data);
        }
    }

    private void Activate(IntPtr window)
    {
        var message = new XClientMessage
        {
            Type = ClientMessage,
            Window = window,
            MessageType = XInternAtom(_display, "_NET_ACTIVE_WINDOW", false),
            Format = 32,
            Data0 = SourceIsPager,
        };
        _ = XSendEvent(_display, XDefaultRootWindow(_display), false, SubstructureMask, ref message);
        _ = XFlush(_display);
    }

    // Padded to the size of Xlib's XEvent union, which XSendEvent may read in full.
    [StructLayout(LayoutKind.Sequential, Size = 192)]
    private struct XClientMessage
    {
        public int Type;
        public nuint Serial;
        public int SendEvent;
        public IntPtr Display;
        public IntPtr Window;
        public nuint MessageType;
        public int Format;
        public nint Data0;
    }

    [DllImport("libX11.so.6")]
    private static extern IntPtr XOpenDisplay(IntPtr name);

    [DllImport("libX11.so.6")]
    private static extern IntPtr XDefaultRootWindow(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern nuint XInternAtom(IntPtr display, string name, bool onlyIfExists);

    [DllImport("libX11.so.6")]
    private static extern int XGetWindowProperty(
        IntPtr display, IntPtr window, nuint property, nint offset, nint length, bool delete, nuint requestedType,
        out nuint actualType, out int actualFormat, out nuint count, out nuint bytesAfter, out IntPtr data);

    [DllImport("libX11.so.6")]
    private static extern int XSendEvent(
        IntPtr display, IntPtr window, bool propagate, nint mask, ref XClientMessage message);

    [DllImport("libX11.so.6")]
    private static extern int XFlush(IntPtr display);

    [DllImport("libX11.so.6")]
    private static extern int XFree(IntPtr data);

    [DllImport("libX11.so.6")]
    private static extern int XQueryPointer(
        IntPtr display, IntPtr window, out IntPtr root, out IntPtr child,
        out int rootX, out int rootY, out int windowX, out int windowY, out int mask);
}

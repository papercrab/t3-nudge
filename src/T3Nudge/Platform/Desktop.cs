using Avalonia;

namespace T3Nudge.Platform;

/// <summary>What the app needs to know about, or ask of, the T3 Code window.</summary>
internal interface IDesktop
{
    bool IsT3Focused();

    void ShowT3();

    PixelPoint? CursorPosition();
}

internal static class Desktop
{
    public static IDesktop Create()
    {
        if (OperatingSystem.IsWindows())
        {
            return new WindowsDesktop();
        }

        if (OperatingSystem.IsLinux())
        {
            return new LinuxDesktop();
        }

        throw new PlatformNotSupportedException("T3 Nudge runs on Windows and Linux.");
    }
}

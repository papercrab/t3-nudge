using System.Runtime.Versioning;
using Microsoft.Win32;

namespace T3Nudge;

internal enum StartAtLogin
{
    On,
    Off,
}

/// <summary>Starts T3 Nudge when the user signs in. Does not touch T3's files.</summary>
internal static class Autostart
{
    private const string RunValue = "T3Nudge";

    public static bool IsEnabled => Settings.Load<StartAtLogin>() == StartAtLogin.On;

    public static void ApplySaved()
    {
        if (!File.Exists(Settings.PathFor<StartAtLogin>()))
        {
            Settings.Save(StartAtLogin.On);
        }

        Set(IsEnabled);
    }

    public static void Set(bool enabled)
    {
        Settings.Save(enabled ? StartAtLogin.On : StartAtLogin.Off);
        if (Settings.IsTestCopy)
        {
            return;
        }

        try
        {
            if (OperatingSystem.IsWindows())
            {
                SetWindows(enabled);
            }
            else if (OperatingSystem.IsLinux())
            {
                SetLinux(enabled);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            // Some workplaces lock this. The app itself still works.
            Console.Error.WriteLine($"Start at sign-in could not be changed: {e.Message}");
        }
    }

    [SupportedOSPlatform("windows")]
    private static void SetWindows(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        if (enabled)
        {
            key.SetValue(RunValue, $"\"{ExecutablePath()}\" --background");
        }
        else
        {
            key.DeleteValue(RunValue, throwOnMissingValue: false);
        }
    }

    private static void SetLinux(bool enabled)
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create),
            "autostart");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "t3-nudge.desktop");
        if (!enabled)
        {
            File.Delete(path);
            return;
        }

        File.WriteAllText(
            path,
            "[Desktop Entry]\n" +
            "Type=Application\n" +
            "Name=T3 Nudge\n" +
            "Comment=Unofficial pop-up when T3 Code needs an approval or a reply\n" +
            $"Exec=\"{ExecutablePath()}\" --background\n" +
            "Icon=t3-nudge\n" +
            "Terminal=false\n" +
            "X-GNOME-Autostart-enabled=true\n");
    }

    private static string ExecutablePath() =>
        Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "T3Nudge.exe" : "T3Nudge");
}

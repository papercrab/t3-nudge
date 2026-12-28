namespace T3Nudge;

internal enum Appearance
{
    System,
    Light,
    Dark,
}

internal enum PopupSize
{
    Medium,
    Small,
    Large,
}

/// <summary>The app's own preferences. Never touches T3's files.</summary>
internal static class Settings
{
    // %APPDATA%\T3Nudge on Windows, ~/.config/T3Nudge on Linux.
    public static string Directory { get; } = System.IO.Directory.CreateDirectory(
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create),
            "T3Nudge")).FullName;

    /// <summary>Reads a choice, or the first option if none was saved.</summary>
    public static T Load<T>()
        where T : struct, Enum
    {
        try
        {
            return Enum.TryParse<T>(File.ReadAllText(PathOf<T>()), out var value) && Enum.IsDefined(value) ? value : default;
        }
        catch (IOException)
        {
            return default;
        }
    }

    public static void Save<T>(T value)
        where T : struct, Enum => File.WriteAllText(PathOf<T>(), value.ToString());

    public static string PathFor<T>() => Path.Combine(Directory, typeof(T).Name.ToLowerInvariant());

    private static string PathOf<T>() => PathFor<T>();
}

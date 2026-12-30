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

/// <summary>Whether a simple request can be answered, yes or no, from the pop-up.</summary>
internal enum ApproveButton
{
    Shown,
    Hidden,
}

/// <summary>Whether the theme window gets other people's themes from GitHub.</summary>
internal enum CommunityGallery
{
    Off,
    On,
}

/// <summary>The app's own preferences. Never touches T3's files.</summary>
internal static class Settings
{
    private static readonly string? TestHome = Environment.GetEnvironmentVariable("T3NUDGE_HOME") is { Length: > 0 } home ? home : null;

    /// <summary>True for a copy run beside the installed one for testing. It must not change how that one starts.</summary>
    public static bool IsTestCopy => TestHome is not null;

    // %APPDATA%\T3Nudge on Windows, ~/.config/T3Nudge on Linux.
    public static string Directory { get; } = System.IO.Directory.CreateDirectory(
        TestHome is not null
            ? TestHome
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create),
                "T3Nudge")).FullName;

    // Named for the list of themes it once was, so earlier choices still load.
    private static string ThemePath => Path.Combine(Directory, "themeid");

    public static string LoadTheme()
    {
        try
        {
            var id = File.ReadAllText(ThemePath).Trim();
            return Themes.ThemeCatalog.Has(id) ? id : Themes.ThemeCatalog.Default;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return Themes.ThemeCatalog.Default;
        }
    }

    /// <summary>The name the user last put on a theme.</summary>
    public static string LoadCredit() => LoadText("credit");

    public static void SaveCredit(string credit) => SaveText("credit", credit);

    public static string LoadFont() => LoadText("font");

    public static void SaveFont(string id) => SaveText("font", id);

    /// <summary>Where the user dragged the pop-up, or null for the usual corner.</summary>
    public static PopupPlace? LoadPlace() => PopupPlace.Parse(LoadText("place"));

    public static void SavePlace(PopupPlace? place) => Try(() => SaveText("place", place?.ToString() ?? ""));

    public static void SaveTheme(string id) => Try(() => File.WriteAllText(ThemePath, id));

    /// <summary>Reads a choice, or the first option if none was saved.</summary>
    public static T Load<T>()
        where T : struct, Enum
    {
        try
        {
            return Enum.TryParse<T>(File.ReadAllText(PathOf<T>()), out var value) && Enum.IsDefined(value) ? value : default;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return default;
        }
    }

    public static void Save<T>(T value)
        where T : struct, Enum => Try(() => File.WriteAllText(PathOf<T>(), value.ToString()));

    public static string PathFor<T>() => Path.Combine(Directory, typeof(T).Name.ToLowerInvariant());

    // A choice that cannot be saved still works until the app closes, which beats closing it now.
    private static void Try(Action save)
    {
        try
        {
            save();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"A setting could not be saved: {e.Message}");
        }
    }

    private static string LoadText(string name)
    {
        try
        {
            return File.ReadAllText(Path.Combine(Directory, name)).Trim();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return "";
        }
    }

    private static void SaveText(string name, string text) => File.WriteAllText(Path.Combine(Directory, name), text);

    private static string PathOf<T>() => PathFor<T>();
}

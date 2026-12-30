using System.Text;

namespace T3Nudge.Themes;

/// <summary>The built-in themes, then the ones the user made.</summary>
internal static class ThemeCatalog
{
    public const string Default = "Plain";

    private const string CustomPrefix = "custom:";

    private static readonly (string Id, BoxTheme Theme)[] BuiltIn =
    [
        (Default, PlainTheme.Create()),
        ("Ocean", OceanTheme.Create()),
        ("Fruit", FruitTheme.Create()),
        ("StickyNotes", StickyNoteTheme.Create()),
        ("Robots", RobotTheme.Create()),
        ("ModernGirl", ModernGirlTheme.Create()),
        ("FemmeFatale", FemmeFataleTheme.Create()),
        ("Garden", GardenTheme.Create()),
        ("Sports", SportsTheme.Create()),
    ];

    private static readonly SortedDictionary<string, (CustomTheme Source, BoxTheme Theme)> Custom = LoadCustom();

    public static IEnumerable<string> All => BuiltIn.Select(entry => entry.Id).Concat(Custom.Keys);

    private static string Folder => Path.Combine(Settings.Directory, "themes");

    public static IEnumerable<string> BuiltInIds => BuiltIn.Select(entry => entry.Id);

    /// <summary>The ones the user made or added.</summary>
    public static IEnumerable<string> CustomIds => Custom.Keys;

    /// <summary>Finds a theme the user already has, so adding it twice does not make a copy.</summary>
    public static string? Find(CustomTheme theme) => Custom.FirstOrDefault(entry => entry.Value.Source.Json == theme.Json).Key;

    public static bool Has(string id) => All.Contains(id);

    /// <summary>Returns the plain card if the theme is gone.</summary>
    public static BoxTheme Get(string id) =>
        Custom.TryGetValue(id, out var custom) ? custom.Theme
        : BuiltIn.FirstOrDefault(entry => entry.Id == id).Theme ?? BuiltIn[0].Theme;

    /// <summary>Returns null for a built-in theme.</summary>
    public static CustomTheme? GetCustom(string id) => Custom.TryGetValue(id, out var custom) ? custom.Source : null;

    /// <param name="id">The theme to replace, or null to add one.</param>
    /// <returns>The theme's id.</returns>
    public static string Save(CustomTheme theme, string? id)
    {
        System.IO.Directory.CreateDirectory(Folder);
        if (id is null || !Custom.ContainsKey(id))
        {
            var name = FileNameFor(theme.Name);
            id = CustomPrefix + name;
            for (var i = 2; Custom.ContainsKey(id) || File.Exists(PathFor(id)); i++)
            {
                id = $"{CustomPrefix}{name}-{i}";
            }
        }

        File.WriteAllText(PathFor(id), theme.Json);
        Custom[id] = (theme, theme.ToBoxTheme());
        return id;
    }

    public static void Delete(string id)
    {
        if (Custom.ContainsKey(id))
        {
            File.Delete(PathFor(id));
            Custom.Remove(id);
        }
    }

    private static string PathFor(string id) => Path.Combine(Folder, id[CustomPrefix.Length..] + ".json");

    // The prefix also keeps clear of names Windows reserves, such as "con".
    private static string FileNameFor(string name)
    {
        var letters = new StringBuilder("theme");
        foreach (var part in name.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var word = string.Concat(part.Where(char.IsAsciiLetterOrDigit));
            if (word.Length > 0)
            {
                letters.Append('-').Append(word);
            }
        }

        return letters.ToString();
    }

    private static SortedDictionary<string, (CustomTheme, BoxTheme)> LoadCustom()
    {
        var themes = new SortedDictionary<string, (CustomTheme, BoxTheme)>(StringComparer.Ordinal);
        if (!System.IO.Directory.Exists(Folder))
        {
            return themes;
        }

        foreach (var file in System.IO.Directory.EnumerateFiles(Folder, "*.json"))
        {
            try
            {
                var theme = CustomTheme.Parse(File.ReadAllText(file));
                themes[CustomPrefix + Path.GetFileNameWithoutExtension(file)] = (theme, theme.ToBoxTheme());
            }
            catch (Exception e) when (e is ThemeFormatException or IOException or UnauthorizedAccessException)
            {
                Console.Error.WriteLine($"Skipped {file}: {e.Message}");
            }
        }

        return themes;
    }
}

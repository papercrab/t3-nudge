namespace T3Nudge.Themes;

internal enum ThemeId
{
    Plain,
    Ocean,
    Fruit,
    StickyNotes,
    Robots,
}

internal static class ThemeCatalog
{
    private static readonly Dictionary<ThemeId, BoxTheme> Themes = new()
    {
        [ThemeId.Plain] = PlainTheme.Create(),
        [ThemeId.Ocean] = OceanTheme.Create(),
        [ThemeId.Fruit] = FruitTheme.Create(),
        [ThemeId.StickyNotes] = StickyNoteTheme.Create(),
        [ThemeId.Robots] = RobotTheme.Create(),
    };

    public static IEnumerable<ThemeId> All => Themes.Keys;

    public static BoxTheme Get(ThemeId id) => Themes[id];
}

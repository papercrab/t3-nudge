using Avalonia.Media;
using Avalonia.Styling;

namespace T3Nudge;

internal sealed record ThemePalette(
    Color Surface,
    Color Border,
    Color Text,
    Color Muted,
    Color Accent,
    Color AccentHover,
    Color AccentForeground,
    Color Ghost,
    Color GhostHover);

/// <summary>Colors of T3 Code's stock light and dark themes.</summary>
internal static class T3Theme
{
    private static readonly ThemePalette Dark = new(
        Surface: Color.Parse("#111111"),
        Border: Color.Parse("#2a2a2a"), // T3 uses #191919, too faint around a floating window.
        Text: Color.Parse("#f5f5f5"),
        Muted: Color.Parse("#a3a3a3"),
        Accent: Color.Parse("#346bf1"),
        AccentHover: Color.Parse("#3061d9"),
        AccentForeground: Colors.White,
        Ghost: Color.Parse("#191919"),
        GhostHover: Color.Parse("#222222"));

    private static readonly ThemePalette Light = new(
        Surface: Color.Parse("#ffffff"),
        Border: Color.Parse("#e4e4e7"),
        Text: Color.Parse("#27272a"),
        Muted: Color.Parse("#71717b"),
        Accent: Color.Parse("#1b4ed8"),
        AccentHover: Color.Parse("#3160db"),
        AccentForeground: Colors.White,
        Ghost: Color.Parse("#fafafa"),
        GhostHover: Color.Parse("#f4f4f5"));

    public static ThemePalette For(bool dark) => dark ? Dark : Light;

    public static ThemeVariant Variant(Appearance appearance) => appearance switch
    {
        Appearance.Light => ThemeVariant.Light,
        Appearance.Dark => ThemeVariant.Dark,
        _ => ThemeVariant.Default,
    };
}

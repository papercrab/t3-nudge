using Avalonia;
using Avalonia.Media;

namespace T3Nudge.Themes;

internal static class PlainTheme
{
    public static BoxTheme Create() => new(
        "Plain card",
        "A small T3-style card. This is the default.",
        new Deck([new PlainScene()], _ => "plain"));
}

/// <summary>Compact notification card in T3's stock colors.</summary>
internal sealed record PlainScene : Scene
{
    public override Size CanvasSize => new(420, 300);

    public override Rect BodyRect => new(16, 16, 388, 268);

    public override Thickness BodyPadding => new(20, 16, 20, 16);

    public override int BodyMaxLines => 3;

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        var card = new Rect(1, 1, CanvasSize.Width - 2, CanvasSize.Height - 2);
        context.DrawRectangle(
            new SolidColorBrush(palette.Surface),
            new Pen(new SolidColorBrush(palette.Border), 1.5),
            card,
            16,
            16);
    }
}

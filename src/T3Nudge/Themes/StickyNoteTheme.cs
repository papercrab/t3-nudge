using Avalonia;
using Avalonia.Media;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal enum Fastener
{
    Tape,
    Pin,
    Paperclip,
}

internal static class StickyNoteTheme
{
    private static readonly Color[] Papers =
    [
        Color.Parse("#ffe66d"),
        Color.Parse("#ffb3c7"),
        Color.Parse("#a8dcff"),
        Color.Parse("#b9f0a8"),
        Color.Parse("#ffc78a"),
        Color.Parse("#d9c2ff"),
    ];

    public static BoxTheme Create() => new(
        "Sticky notes",
        "A stack of paper notes in changing colors.",
        new Deck(
            from front in Papers
            from back in Papers
            where front != back
            from fastener in Enum.GetValues<Fastener>()
            select new StickyNoteScene(front, back, fastener),
            scene => ((StickyNoteScene)scene).Front));
}

/// <summary>A paper note on top of another. Paper stays bright in dark mode.</summary>
internal sealed record StickyNoteScene(Color Front, Color Back, Fastener Fastener) : Scene
{
    private static readonly Rect Note = new(62, 50, 496, 346);
    private const double Fold = 52;

    public override ThemePalette Palette(bool dark) => new(
        Surface: Front,
        Border: Mix(Front, InkColor, 0.45),
        Text: InkColor,
        Muted: Mix(InkColor, Front, 0.2),
        Accent: InkColor,
        AccentHover: Mix(InkColor, Colors.White, 0.15),
        AccentForeground: Colors.White,
        Ghost: Mix(Front, Colors.White, 0.45),
        GhostHover: Mix(Front, Colors.White, 0.7));

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        var edge = new Pen(new SolidColorBrush(InkColor, 0.35), 1.5, lineJoin: PenLineJoin.Round);
        DrawTilted(context, Mix(Back, InkColor, 0.12), edge, 5);
        DrawTilted(context, Back, edge, -4);

        // The front note, with its lower-right corner folded up.
        var (l, t, r, b) = (Note.Left, Note.Top, Note.Right, Note.Bottom);
        context.DrawGeometry(
            new SolidColorBrush(Front), edge, Shape(FormattableString.Invariant($"M{l} {t} H{r} V{b - Fold} L{r - Fold} {b} H{l} Z")));
        context.DrawGeometry(
            new SolidColorBrush(Mix(Front, InkColor, 0.18)), edge,
            Shape(FormattableString.Invariant($"M{r} {b - Fold} L{r - Fold} {b} C{r - Fold + 6} {b - 20} {r - Fold + 4} {b - 36} {r - Fold - 4} {b - Fold - 4} C{r - 36} {b - Fold + 4} {r - 20} {b - Fold + 4} {r} {b - Fold} Z")));

        switch (Fastener)
        {
            case Fastener.Tape:
                using (context.PushTransform(TiltAround(new Point(310, 48), -3)))
                {
                    context.DrawRectangle(new SolidColorBrush(Color.Parse("#e8f4ff"), 0.85), edge, new Rect(240, 30, 140, 38));
                }

                break;
            case Fastener.Pin:
                context.DrawGeometry(new SolidColorBrush(InkColor, 0.25), null, Oval(318, 72, 20, 8));
                context.DrawGeometry(new SolidColorBrush(Color.Parse("#e5383b")), edge, Union(Oval(310, 50, 24), Oval(310, 36, 15)));
                context.DrawGeometry(new SolidColorBrush(Colors.White, 0.6), null, Oval(303, 31, 5));
                break;
            case Fastener.Paperclip:
                context.DrawGeometry(
                    new SolidColorBrush(Color.Parse("#8fa3bd")), edge,
                    Line("M470 76 L470 34 C470 12 500 12 500 34 L500 84 C500 98 480 98 480 84 L480 40", 5));
                break;
        }
    }

    private static void DrawTilted(DrawingContext context, Color color, Pen edge, double degrees)
    {
        using (context.PushTransform(TiltAround(Note.Center, degrees)))
        {
            context.DrawRectangle(new SolidColorBrush(color), edge, Note);
        }
    }

    private static Matrix TiltAround(Point center, double degrees) =>
        Matrix.CreateTranslation(-center.X, -center.Y)
        * Matrix.CreateRotation(degrees * Math.PI / 180)
        * Matrix.CreateTranslation(center.X, center.Y);
}

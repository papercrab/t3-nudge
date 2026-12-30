using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace T3Nudge.Themes;

/// <summary>
/// A glass object that is the notification. The message lies straight on it, with no frame or panel,
/// and what is inside shows through. It keeps its colors in light and dark mode.
/// </summary>
/// <param name="Text">Where the message goes. It must lie inside the body.</param>
/// <param name="Outline">Outline of the glass. Draw it by hand: curved and a little uneven, never a rounded box.</param>
internal sealed record ObjectScene(string Name, Rect Text, string Outline, ThemePalette Colors) : Scene
{
    /// <summary>A bookish face for the title. Falls back to the app font.</summary>
    public static readonly FontFamily Print = new("Georgia, Liberation Serif, DejaVu Serif, fonts:Inter#Inter");

    /// <summary>Color of the glass, from top to bottom, before anything is put in it.</summary>
    public required string[] Tones { get; init; }

    /// <summary>How much of the surface color covers what is inside.</summary>
    public double Frost { get; init; } = 0.62;

    /// <summary>Parts behind the body.</summary>
    public Action<DrawingContext>? Back { get; init; }

    /// <summary>What is in the glass. Seen blurred.</summary>
    public required Action<DrawingContext> Inside { get; init; }

    /// <summary>Parts in front of the body.</summary>
    public Action<DrawingContext>? Front { get; init; }

    /// <summary>A font that suits the object, unless the user picked their own.</summary>
    public FontFamily? Lettering { get; init; }

    public override Rect BodyRect => Text;

    public override Thickness BodyPadding => default;

    public override FontFamily TitleFont => PopupFonts.IsDefault && Lettering is { } own ? own : base.TitleFont;

    public override Glass Glass => new(Shapes.Shape(Outline), Colors.Surface, Frost);

    public static Deck Deck(params ObjectScene[] objects) => new(objects, scene => scene);

    /// <summary>Colors for a message on glass.</summary>
    public static ThemePalette On(string glass, string text, string muted, string button, string buttonText, string plain)
    {
        var (ground, ink, accent, label, ghost) = (Color.Parse(glass), Color.Parse(text), Color.Parse(button), Color.Parse(buttonText), Color.Parse(plain));
        return new(
            Surface: ground,
            Border: Shapes.Mix(ground, ink, 0.45),
            Text: ink,
            Muted: Shapes.Mix(Color.Parse(muted), ink, 0.4),
            Accent: accent,
            AccentHover: Shapes.Mix(accent, label.R + label.G + label.B > 384 ? Avalonia.Media.Colors.Black : Avalonia.Media.Colors.White, 0.15),
            AccentForeground: label,
            Ghost: ghost,
            GhostHover: Shapes.Mix(ghost, ink, 0.12));
    }

    public override ThemePalette Palette(bool dark) => Colors;

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        Back?.Invoke(context);

        var body = Shapes.Shape(Outline);
        for (var spread = 1; spread <= 4; spread++)
        {
            using (context.PushTransform(Matrix.CreateTranslation(0, spread * 1.3)))
            {
                context.DrawGeometry(null, new Pen(new SolidColorBrush(Avalonia.Media.Colors.Black, 0.07), spread * 2.2, lineJoin: PenLineJoin.Round), body);
            }
        }

        context.DrawGeometry(Draft.Down(Tones), null, body);
        using (context.PushGeometryClip(body))
        {
            Inside(context);
        }
    }

    public override void DrawOver(DrawingContext context) => Front?.Invoke(context);
}

/// <summary>Drawing for glass objects.</summary>
internal static class Draft
{
    public static IBrush Solid(string color) => new SolidColorBrush(Color.Parse(color));

    /// <summary>A gradient from top to bottom, evenly spaced.</summary>
    public static IBrush Down(params string[] colors)
    {
        var brush = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(0, 1, RelativeUnit.Relative) };
        for (var i = 0; i < colors.Length; i++)
        {
            brush.GradientStops.Add(new GradientStop(Color.Parse(colors[i]), (double)i / (colors.Length - 1)));
        }

        return brush;
    }

    public static void Fill(this DrawingContext context, string color, string path) => context.Fill(color, Shapes.Shape(path));

    public static void Fill(this DrawingContext context, string color, Geometry shape) => context.DrawGeometry(Solid(color), null, shape);

    public static void Fill(this DrawingContext context, IBrush brush, string path) => context.DrawGeometry(brush, null, Shapes.Shape(path));

    public static void Fill(this DrawingContext context, IBrush brush, Geometry shape) => context.DrawGeometry(brush, null, shape);

    /// <summary>A brush stroke with round ends.</summary>
    public static void Stroke(this DrawingContext context, string color, double thickness, FormattableString path) => context.DrawGeometry(
        null,
        new Pen(Solid(color), thickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round),
        Shapes.Shape(FormattableString.Invariant(path)));

    /// <summary>A flower seen from above.</summary>
    public static void Bloom(this DrawingContext context, double x, double y, double size, string petal, string shade, string heart, int petals = 6)
    {
        for (var i = 0; i < petals * 2; i++)
        {
            var back = i < petals;
            var turn = (i * 360.0 / petals) + (back ? 180.0 / petals : 0) + (i * 13 % 9);
            context.Fill(back ? shade : petal, Shapes.Leaf(x, y, back ? size : size * 0.86, size * 0.42, turn));
        }

        context.Fill(heart, Shapes.Oval(x, y, size * 0.17));
    }

    public static void Letters(this DrawingContext context, string color, string text, double size, double x, double y, FontFamily? font = null)
    {
        var line = new FormattedText(
            text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(font ?? NotificationView.UiFont, weight: FontWeight.Bold), size, Solid(color));
        context.DrawText(line, new Point(x - (line.Width / 2), y - (line.Height / 2)));
    }
}

using Avalonia;
using Avalonia.Media;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal sealed record Layer(Color Color, Geometry Shape);

/// <summary>A large character whose body is the notification box.</summary>
/// <param name="Limbs">Parts merged with the body into one outline.</param>
/// <param name="FriendSpots">Top-left corners of the two 64x64 areas for small characters.</param>
internal sealed record Host(string Name, Geometry[] Limbs, Point[] FriendSpots)
{
    /// <summary>Tints the box and buttons. Without it, T3's own colors are used.</summary>
    public Color? Tint { get; init; }

    public Point[] Eyes { get; init; } = [];

    public Layer[] Behind { get; init; } = [];

    public Layer[] InFront { get; init; } = [];
}

/// <summary>A small character drawn in a 64x64 area beside the host.</summary>
internal sealed record Friend(string Name, Layer[] Layers, Point? Eye = null);

internal sealed record CharacterScene(Host Host, Friend First, Friend Second) : Scene
{
    public static Deck Deck(Host[] hosts, Friend[] friends) => new(
        from host in hosts
        from first in friends
        from second in friends
        where first != second
        select new CharacterScene(host, first, second),
        scene => ((CharacterScene)scene).Host);

    public override ThemePalette Palette(bool dark)
    {
        var stock = base.Palette(dark);
        if (Host.Tint is not { } tint)
        {
            return stock;
        }

        var luminance = ((0.2126 * tint.R) + (0.7152 * tint.G) + (0.0722 * tint.B)) / 255;
        return stock with
        {
            Surface = Mix(stock.Surface, tint, dark ? 0.12 : 0.14),
            Muted = Mix(stock.Muted, stock.Text, 0.4),
            Accent = tint,
            AccentHover = Mix(tint, InkColor, 0.12),
            AccentForeground = luminance > 0.45 ? InkColor : Colors.White,
        };
    }

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        DrawLayers(context, Host.Behind, 2);

        var outline = Union([new RectangleGeometry(Body, 64, 64), .. Host.Limbs]);
        var pen = new Pen(new SolidColorBrush(palette.Accent), 3, lineJoin: PenLineJoin.Round);
        context.DrawGeometry(new SolidColorBrush(palette.Surface), pen, outline);

        DrawLayers(context, Host.InFront, 2);
        foreach (var eye in Host.Eyes)
        {
            DrawEye(context, eye, 9);
        }

        DrawFriend(context, First, Host.FriendSpots[0]);
        DrawFriend(context, Second, Host.FriendSpots[1]);
    }

    private static void DrawFriend(DrawingContext context, Friend friend, Point spot)
    {
        using (context.PushTransform(Matrix.CreateTranslation(spot.X, spot.Y)))
        {
            DrawLayers(context, friend.Layers, 1.5);
            if (friend.Eye is { } eye)
            {
                DrawEye(context, eye, 4);
            }
        }
    }

    private static void DrawLayers(DrawingContext context, Layer[] layers, double outline)
    {
        var pen = new Pen(Ink, outline, lineJoin: PenLineJoin.Round);
        foreach (var layer in layers)
        {
            context.DrawGeometry(new SolidColorBrush(layer.Color), pen, layer.Shape);
        }
    }

    private static void DrawEye(DrawingContext context, Point center, double radius)
    {
        context.DrawEllipse(Brushes.White, new Pen(Ink, 1), center, radius, radius);
        context.DrawEllipse(Ink, null, center, radius * 0.55, radius * 0.55);
    }
}

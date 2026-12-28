using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace T3Nudge.Themes;

/// <summary>Short names for the geometry the themes are drawn from.</summary>
internal static class Shapes
{
    public static readonly Color InkColor = Color.Parse("#17202e");
    public static readonly IBrush Ink = new SolidColorBrush(InkColor);

    public static Geometry Shape(string path) => Geometry.Parse(path);

    /// <summary>A path drawn with a thick, round-ended stroke.</summary>
    public static Geometry Line(string path, double thickness) => Geometry.Parse(path).GetWidenedGeometry(
        new Pen(Brushes.Black, thickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round));

    public static Geometry Oval(double x, double y, double radiusX, double? radiusY = null)
    {
        var height = radiusY ?? radiusX;
        return new EllipseGeometry(new Rect(x - radiusX, y - height, radiusX * 2, height * 2));
    }

    /// <summary>A pointed leaf growing from a point. Zero degrees is straight up.</summary>
    public static Geometry Leaf(double x, double y, double length, double width, double degrees)
    {
        var angle = degrees * Math.PI / 180;
        string At(double along, double across) => string.Create(
            CultureInfo.InvariantCulture,
            $"{x + (Math.Sin(angle) * along) + (Math.Cos(angle) * across):0.##} {y - (Math.Cos(angle) * along) + (Math.Sin(angle) * across):0.##}");
        return Geometry.Parse(
            $"M{At(0, 0)} C{At(length * 0.25, width)} {At(length * 0.7, width * 0.7)} {At(length, 0)} "
            + $"C{At(length * 0.7, -width * 0.7)} {At(length * 0.25, -width)} {At(0, 0)} Z");
    }

    public static Geometry Union(params Geometry[] parts) =>
        parts.Aggregate((a, b) => new CombinedGeometry(GeometryCombineMode.Union, a, b));

    public static Color Mix(Color from, Color to, double amount) => Color.FromRgb(
        (byte)(from.R + ((to.R - from.R) * amount)),
        (byte)(from.G + ((to.G - from.G) * amount)),
        (byte)(from.B + ((to.B - from.B) * amount)));
}

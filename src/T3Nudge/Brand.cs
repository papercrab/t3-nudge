using System.Globalization;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;

namespace T3Nudge;

/// <summary>A shape in the brand's colors, which redraws when the window goes light or dark.</summary>
internal abstract class BrandShape : Control
{
    protected BrandShape() => ActualThemeVariantChanged += (_, _) => InvalidateVisual();

    protected IBrush Ink => Find(Ui.InkKey);

    protected IBrush Accent => Find(Ui.AccentKey);

    protected IBrush Edge => Find(Ui.EdgeKey);

    private IBrush Find(string key) => this.TryFindResource(key, ActualThemeVariant, out var found) && found is IBrush brush ? brush : Brushes.Gray;
}

/// <summary>
/// The Paper Crab. Its drawing never changes, only what it holds, which here is a message.
/// Use it at 90 pixels or larger.
/// </summary>
internal sealed class CrabMark : BrandShape
{
    private const double Box = 690;
    private const string AccentInFile = "#B08D57";

    private static readonly IReadOnlyList<(Geometry Shape, bool IsAccent, double Line)> Parts = Load();

    public override void Render(DrawingContext context)
    {
        var scale = Math.Min(Bounds.Width, Bounds.Height) / Box;
        using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(Bounds.Width / 2, Bounds.Height / 2)))
        {
            foreach (var (shape, isAccent, line) in Parts)
            {
                var brush = isAccent ? Accent : Ink;
                context.DrawGeometry(line > 0 ? null : brush, line > 0 ? new Pen(brush, line) : null, shape);
            }
        }
    }

    private static List<(Geometry, bool, double)> Load()
    {
        using var file = AssetLoader.Open(new Uri("avares://T3Nudge/Assets/crab.svg"));
        return XDocument.Load(file).Descendants().Where(part => part.Name.LocalName == "path").Select(part =>
        {
            var line = (string?)part.Attribute("stroke-width") is { } width ? double.Parse(width, CultureInfo.InvariantCulture) : 0;
            var color = (string?)part.Attribute(line > 0 ? "stroke" : "fill");
            return (Geometry.Parse((string)part.Attribute("d")!), color == AccentInFile, line);
        }).ToList();
    }
}

/// <summary>A strip of the slanted lines that shade the crab. Divides a page.</summary>
internal sealed class Hatching : BrandShape
{
    private const double Gap = 9;

    public Hatching() => Height = 9;

    public override void Render(DrawingContext context)
    {
        var pen = new Pen(Edge, 1.5);
        using (context.PushClip(new Rect(Bounds.Size)))
        {
            for (var x = -Bounds.Height; x < Bounds.Width; x += Gap)
            {
                context.DrawLine(pen, new Point(x, Bounds.Height), new Point(x + Bounds.Height, 0));
            }
        }
    }
}

/// <summary>A row of the crab's diamond eyes, with one lit to show the place.</summary>
internal sealed class Diamonds : BrandShape
{
    private const double Step = 20;
    private int _count = 1;
    private int _lit;

    public Diamonds() => (Width, Height) = (Step, 16);

    public void Show(int count, int lit)
    {
        (_count, _lit) = (count, lit);
        Width = count * Step;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        for (var i = 0; i < _count; i++)
        {
            var (x, y) = ((i + 0.5) * Step, Bounds.Height / 2);
            var size = i == _lit ? 1.0 : 0.7;
            var eye = new PolylineGeometry([new(x, y - (7 * size)), new(x + (6 * size), y), new(x, y + (7 * size)), new(x - (6 * size), y)], true);
            context.DrawGeometry(i == _lit ? Accent : Edge, null, eye);
        }
    }
}

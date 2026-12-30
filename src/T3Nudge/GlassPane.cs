using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Turns part of a scene into glass by drawing it again, blurred and tinted.</summary>
internal sealed class GlassPane : Panel
{
    private readonly SceneView _frosted = new() { Effect = new BlurEffect { Radius = 34 } };
    private readonly Panel _body;
    private readonly GlassSurface _surface = new();

    public GlassPane()
    {
        _body = new Panel { Children = { _frosted } };
        Children.Add(_body);
        Children.Add(_surface);
    }

    public void Show(Scene scene, ThemePalette palette)
    {
        IsVisible = scene.Glass is not null;
        if (scene.Glass is not { } glass)
        {
            return;
        }

        _body.Clip = glass.Shape;
        _frosted.Show(scene, palette);
        _surface.Show(scene, glass);
    }

    /// <summary>The tint, and whatever sits in front.</summary>
    private sealed class GlassSurface : Control
    {
        private Scene? _scene;
        private Glass? _glass;

        public void Show(Scene scene, Glass glass)
        {
            _scene = scene;
            _glass = glass;
            InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            if (_glass is not { } glass)
            {
                return;
            }

            context.DrawGeometry(new SolidColorBrush(glass.Tint, glass.Frost), null, glass.Shape);
            _scene?.DrawOver(context);
        }
    }
}

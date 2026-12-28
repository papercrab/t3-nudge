using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace T3Nudge.Themes;

/// <summary>One drawing of the notification box.</summary>
internal abstract record Scene
{
    public static readonly Size Canvas = new(640, 460);

    /// <summary>The part of every scene that holds the text. Keep artwork out of it.</summary>
    public static readonly Rect Body = new(80, 90, 460, 280);

    /// <summary>The small line above the title.</summary>
    public virtual string Kicker => "T3 Code";

    public virtual Size CanvasSize => Canvas;

    public virtual Rect BodyRect => Body;

    public virtual Thickness BodyPadding => new(42, 18, 42, 20);

    public virtual int BodyMaxLines => 4;

    public virtual ThemePalette Palette(bool dark) => T3Theme.For(dark);

    public abstract void Draw(DrawingContext context, ThemePalette palette);
}

/// <summary>A selectable look, which deals a different scene for each notification.</summary>
internal sealed class BoxTheme(string name, string description, Deck deck)
{
    public string Name { get; } = name;

    public string Description { get; } = description;

    public Scene Next() => deck.Next();
}

/// <summary>Deals every combination once, in random order, before repeating any.</summary>
/// <param name="lead">The most visible part of a scene. Avoided twice in a row.</param>
internal sealed class Deck(IEnumerable<Scene> scenes, Func<Scene, object> lead)
{
    private readonly Scene[] _all = scenes.ToArray();
    private readonly Queue<Scene> _queue = new();
    private object? _lastLead;

    public int Count => _all.Length;

    public Scene Next()
    {
        if (_queue.Count == 0)
        {
            Random.Shared.Shuffle(_all);
            foreach (var scene in _all)
            {
                _queue.Enqueue(scene);
            }
        }

        for (var i = _queue.Count; i > 1 && Equals(lead(_queue.Peek()), _lastLead); i--)
        {
            _queue.Enqueue(_queue.Dequeue());
        }

        var next = _queue.Dequeue();
        _lastLead = lead(next);
        return next;
    }
}

/// <summary>Paints a scene.</summary>
internal sealed class SceneView : Control
{
    private Scene? _scene;
    private ThemePalette? _palette;

    public void Show(Scene scene, ThemePalette palette)
    {
        _scene = scene;
        _palette = palette;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        if (_scene is not null && _palette is not null)
        {
            _scene.Draw(context, _palette);
        }
    }
}

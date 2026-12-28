using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>The themed box with its text and buttons. Used by the pop-up and the theme previews.</summary>
internal sealed class NotificationView : Panel
{
    public static readonly FontFamily UiFont = new("fonts:Inter#Inter");

    private readonly SceneView _artwork = new();
    private readonly TextBlock _kicker = Line(15);
    private readonly TextBlock _title = Line(24, FontWeight.SemiBold);
    private readonly TextBlock _kind = Line(17);
    private readonly TextBlock _body = new()
    {
        FontSize = 19,
        LineHeight = 26,
        MaxLines = 4,
        TextWrapping = TextWrapping.Wrap,
        TextTrimming = TextTrimming.CharacterEllipsis,
        ClipToBounds = true,
        VerticalAlignment = VerticalAlignment.Top,
    };

    private readonly Button _showT3 = ActionButton("Show T3");
    private readonly Button _dismiss = ActionButton("Dismiss");
    private readonly TextBlock _themesText = new() { Text = "Change theme", FontSize = 14, TextDecorations = TextDecorations.Underline };
    private readonly Button _themes;
    private readonly Border _text;
    private Scene? _scene;

    public NotificationView()
    {
        Width = Scene.Canvas.Width;
        Height = Scene.Canvas.Height;

        _showT3.Click += (_, _) => ShowT3Requested?.Invoke();
        _dismiss.Click += (_, _) => DismissRequested?.Invoke();

        _themes = new Button
        {
            Content = _themesText,
            Padding = default,
            MinHeight = 0,
            BorderThickness = default,
            Cursor = new Cursor(StandardCursorType.Hand),
            IsVisible = false,
        };
        _themes.Click += (_, _) => ThemesRequested?.Invoke();
        Grid.SetColumn(_themes, 1);
        var kindRow = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Children = { _kind, _themes } };

        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("*,12,*"), Margin = new Thickness(0, 10, 0, 0) };
        Grid.SetColumn(_dismiss, 2);
        buttons.Children.Add(_showT3);
        buttons.Children.Add(_dismiss);

        _body.Margin = new Thickness(0, 8, 0, 0);
        var header = new StackPanel { Spacing = 3, Children = { _kicker, _title, kindRow } };
        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto"),
            ClipToBounds = true,
        };
        Grid.SetRow(_body, 1);
        Grid.SetRow(buttons, 2);
        layout.Children.Add(header);
        layout.Children.Add(_body);
        layout.Children.Add(buttons);

        _text = new Border { Child = layout, ClipToBounds = true };
        Children.Add(_artwork);
        Children.Add(_text);

        ActualThemeVariantChanged += (_, _) => ApplyScene();
    }

    public event Action? ShowT3Requested;

    public event Action? DismissRequested;

    public event Action? ThemesRequested;

    /// <summary>Off in the previews, which are already in the theme window.</summary>
    public bool ShowsThemeLink
    {
        get => _themes.IsVisible;
        set => _themes.IsVisible = value;
    }

    public void Display(PendingRequest request, Scene scene)
    {
        _title.Text = request.Title;
        _kind.Text = request.Kind;
        _body.Text = request.Body;
        _scene = scene;
        ApplyScene();
    }

    private void ApplyScene()
    {
        if (_scene is null)
        {
            return;
        }

        Width = _scene.CanvasSize.Width;
        Height = _scene.CanvasSize.Height;
        _body.MaxLines = _scene.BodyMaxLines;
        _text.Margin = new Thickness(
            _scene.BodyRect.Left,
            _scene.BodyRect.Top,
            _scene.CanvasSize.Width - _scene.BodyRect.Right,
            _scene.CanvasSize.Height - _scene.BodyRect.Bottom);
        _text.Padding = _scene.BodyPadding;

        var palette = _scene.Palette(ActualThemeVariant != ThemeVariant.Light);
        _artwork.Show(_scene, palette);
        _kicker.Text = _scene.Kicker;
        _kicker.Foreground = _kind.Foreground = new SolidColorBrush(palette.Muted);
        _title.Foreground = _body.Foreground = new SolidColorBrush(palette.Text);
        _themesText.Foreground = new SolidColorBrush(palette.Text);
        Paint(_themes, Colors.Transparent, Colors.Transparent, palette.Text, Colors.Transparent);
        Paint(_showT3, palette.Accent, palette.AccentHover, palette.AccentForeground, palette.Accent);
        Paint(_dismiss, palette.Ghost, palette.GhostHover, palette.Text, palette.Border);
    }

    private static void Paint(Button button, Color background, Color hover, Color foreground, Color border)
    {
        foreach (var (state, fill) in new[] { ("", background), ("PointerOver", hover), ("Pressed", hover) })
        {
            button.Resources["ButtonBackground" + state] = new SolidColorBrush(fill);
            button.Resources["ButtonForeground" + state] = new SolidColorBrush(foreground);
            button.Resources["ButtonBorderBrush" + state] = new SolidColorBrush(border);
        }
    }

    private static TextBlock Line(double size, FontWeight weight = FontWeight.Normal) => new()
    {
        FontSize = size,
        FontWeight = weight,
        TextTrimming = TextTrimming.CharacterEllipsis,
    };

    private static Button ActionButton(string text) => new()
    {
        Content = text,
        Height = 44,
        FontSize = 18,
        FontWeight = FontWeight.Medium,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(22),
        HorizontalAlignment = HorizontalAlignment.Stretch,
        HorizontalContentAlignment = HorizontalAlignment.Center,
        VerticalContentAlignment = VerticalAlignment.Center,
    };
}

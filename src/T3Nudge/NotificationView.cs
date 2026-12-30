using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>The themed box with its text and buttons. Used by the pop-up and the theme previews.</summary>
internal sealed class NotificationView : Panel
{
    /// <summary>The app's own font: Nunito, then Inter for the few signs it lacks.</summary>
    public static readonly FontFamily UiFont = new("avares://T3Nudge/Assets/Fonts#Nunito, fonts:Inter#Inter");

    private readonly SceneView _artwork = new();
    private readonly GlassPane _glass = new();
    private readonly TextBlock _kicker = Line(15);
    private readonly TextBlock _title = Line(24, FontWeight.Bold);
    private readonly TextBlock _kind = Line(17);
    private readonly TextBlock _body = new()
    {
        Margin = new Thickness(0, 0, 8, 0), // Clear of the scroll bar.
        FontSize = 19,
        FontWeight = FontWeight.Medium,
        LineHeight = 26,
        MaxLines = 4,
        TextWrapping = TextWrapping.Wrap,
        TextTrimming = TextTrimming.CharacterEllipsis,
        ClipToBounds = true,
        VerticalAlignment = VerticalAlignment.Top,
    };

    private readonly ScrollViewer _bodyArea;
    private readonly Button _approve = ActionButton("");
    private readonly Grid _buttons = new() { Margin = new Thickness(0, 10, 0, 0) };

    // A pop-up can appear under a click meant for something else, so Approve wakes up late.
    private readonly DispatcherTimer _wake = new() { Interval = TimeSpan.FromMilliseconds(800) };
    private bool _offersApprove;
    private bool _hasReadAll;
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

        _approve.Click += (_, _) => ApproveOrReadOn();
        _wake.Tick += (_, _) =>
        {
            _wake.Stop();
            _approve.IsEnabled = true;
        };
        _buttons.Children.AddRange([_approve, _showT3, _dismiss]);

        _bodyArea = new ScrollViewer
        {
            Content = _body,
            Margin = new Thickness(0, 8, 0, 0),
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };

        // Not ScrollChanged, which stays silent when the next request is the same size.
        _bodyArea.LayoutUpdated += (_, _) => CheckReadAll();
        var header = new StackPanel { Spacing = 3, Children = { _kicker, _title, kindRow } };
        var layout = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto"),
            ClipToBounds = true,
        };
        Grid.SetRow(_bodyArea, 1);
        Grid.SetRow(_buttons, 2);
        layout.Children.Add(header);
        layout.Children.Add(_bodyArea);
        layout.Children.Add(_buttons);

        _text = new Border { Child = layout, ClipToBounds = true };
        Children.Add(_artwork);
        Children.Add(_glass);
        Children.Add(_text);

        ActualThemeVariantChanged += (_, _) => ApplyScene();
    }

    public event Action? ShowT3Requested;

    public event Action? DismissRequested;

    public event Action? ApproveRequested;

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
        _offersApprove = request.CanApprove;
        _hasReadAll = false;
        _bodyArea.Offset = default;
        _body.InvalidateMeasure();
        ApplyScene();
        CheckReadAll();
    }

    /// <summary>Shows only the drawing and these words, for a picture that is not a notification.</summary>
    public void DisplayPicture(string title, string byline, string description, Scene scene)
    {
        Display(new PendingRequest("picture", "", title, byline, description, false), scene);
        _kicker.IsVisible = _buttons.IsVisible = false;
    }

    public void ShowApproving()
    {
        _wake.Stop();
        _approve.IsEnabled = false;
        _approve.Content = "Approving";
    }

    /// <summary>Replaces the Approve button with a message.</summary>
    public void ShowNotice(string text)
    {
        _offersApprove = false;
        _body.Text = text;
        _bodyArea.Offset = default;
        ApplyScene();
    }

    // Text that does not fit has to be scrolled through before it can be approved.
    private void ApproveOrReadOn()
    {
        if (_hasReadAll)
        {
            ApproveRequested?.Invoke();
        }
        else
        {
            _bodyArea.PageDown();
        }
    }

    private void CheckReadAll()
    {
        if (!_offersApprove || _hasReadAll)
        {
            return;
        }

        // Nothing is measured until the pop-up has been laid out.
        var isLaidOut = _bodyArea.Viewport.Height > 0 && _body.IsMeasureValid && _body.IsArrangeValid;
        _hasReadAll = isLaidOut && _bodyArea.Offset.Y + _bodyArea.Viewport.Height >= _bodyArea.Extent.Height - 2;
        _approve.Content = _hasReadAll ? "Approve" : "Read more";
        if (_hasReadAll)
        {
            _approve.IsEnabled = false;
            _wake.Stop();
            _wake.Start();
        }
        else
        {
            _wake.Stop();
            _approve.IsEnabled = true;
        }
    }

    private void ApplyScene()
    {
        if (_scene is null)
        {
            return;
        }

        Width = _scene.CanvasSize.Width;
        Height = _scene.CanvasSize.Height;
        _body.MaxLines = _offersApprove ? 0 : _scene.BodyMaxLines;
        _approve.IsVisible = _offersApprove;
        _buttons.ColumnDefinitions = new ColumnDefinitions(_offersApprove ? "*,8,*,8,*" : "0,0,*,12,*");
        Grid.SetColumn(_showT3, 2);
        Grid.SetColumn(_dismiss, 4);
        foreach (var button in new[] { _approve, _showT3, _dismiss })
        {
            button.FontSize = _offersApprove ? 16 : 18;
        }

        _text.Margin = new Thickness(
            _scene.BodyRect.Left,
            _scene.BodyRect.Top,
            _scene.CanvasSize.Width - _scene.BodyRect.Right,
            _scene.CanvasSize.Height - _scene.BodyRect.Bottom);
        _text.Padding = _scene.BodyPadding;

        var palette = _scene.Palette(ActualThemeVariant != ThemeVariant.Light);
        _artwork.Show(_scene, palette);
        _glass.Show(_scene, palette);
        TextElement.SetFontFamily(this, PopupFonts.Current.Family);
        _title.FontFamily = _scene.TitleFont;
        _kicker.Text = _scene.Kicker;
        _kicker.Foreground = _kind.Foreground = new SolidColorBrush(palette.Muted);
        _title.Foreground = _body.Foreground = new SolidColorBrush(palette.Text);
        _themesText.Foreground = new SolidColorBrush(palette.Text);
        Paint(_themes, Colors.Transparent, Colors.Transparent, palette.Text, Colors.Transparent);
        foreach (var button in new[] { _approve, _showT3, _dismiss })
        {
            if (button == _approve || (button == _showT3 && !_offersApprove))
            {
                Paint(button, palette.Accent, palette.AccentHover, palette.AccentForeground, palette.Accent);
                if (_scene.Glass is not null)
                {
                    PaintGlass(button, palette.Accent, palette.AccentHover, 0.94);
                }
            }
            else
            {
                Paint(button, palette.Ghost, palette.GhostHover, palette.Text, palette.Border);
                if (_scene.Glass is not null)
                {
                    PaintGlass(button, palette.Ghost, palette.GhostHover, 0.42);
                }
            }
        }
    }

    /// <summary>Makes a painted button look like a thinner piece of the same glass.</summary>
    private static void PaintGlass(Button button, Color color, Color hover, double opacity)
    {
        static Color Fade(Color color, double opacity) => Color.FromArgb((byte)(opacity * 255), color.R, color.G, color.B);

        foreach (var (state, fill) in new[] { ("", color), ("PointerOver", hover), ("Pressed", hover), ("Disabled", hover) })
        {
            button.Resources["ButtonBackground" + state] = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new GradientStop(Fade(Shapes.Mix(fill, Colors.White, 0.1), opacity), 0),
                    new GradientStop(Fade(fill, opacity), 1),
                ],
            };
            button.Resources["ButtonBorderBrush" + state] = Brushes.Transparent;
        }
    }

    private static void Paint(Button button, Color background, Color hover, Color foreground, Color border)
    {
        foreach (var (state, fill) in new[] { ("", background), ("PointerOver", hover), ("Pressed", hover), ("Disabled", hover) })
        {
            button.Resources["ButtonBackground" + state] = new SolidColorBrush(fill);
            button.Resources["ButtonForeground" + state] = new SolidColorBrush(foreground);
            button.Resources["ButtonBorderBrush" + state] = new SolidColorBrush(border);
        }
    }

    private static TextBlock Line(double size, FontWeight weight = FontWeight.Medium) => new()
    {
        FontSize = size,
        LineHeight = Math.Round(size * 1.2), // The font's own is too tall for four lines of message.
        FontWeight = weight,
        TextTrimming = TextTrimming.CharacterEllipsis,
    };

    private static Button ActionButton(string text) => new()
    {
        Content = text,
        Height = 44,
        Padding = new Thickness(4, 0),
        FontWeight = FontWeight.SemiBold,
        BorderThickness = new Thickness(1),
        Cursor = new Cursor(StandardCursorType.Hand),
        CornerRadius = new CornerRadius(22),
        HorizontalAlignment = HorizontalAlignment.Stretch,
        HorizontalContentAlignment = HorizontalAlignment.Center,
        VerticalContentAlignment = VerticalAlignment.Center,
    };
}

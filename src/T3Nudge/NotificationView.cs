using Avalonia;
using Avalonia.Automation;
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
    // As far as Avalonia scrolls its own text for one notch of the wheel.
    private const double WheelStep = 50;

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
    private readonly AnswerButton _approve = new("M1,6 L5,10 L12,2");
    private readonly AnswerButton _decline = new("M2,2 L11,11 M11,2 L2,11");
    private readonly Grid _buttons = new() { Margin = new Thickness(0, 10, 0, 0) };

    // A pop-up can appear under a click meant for something else, so the answers wake up late.
    private readonly DispatcherTimer _wake = new() { Interval = TimeSpan.FromMilliseconds(800) };
    private bool _offersAnswers;
    private bool _hasReadAll;
    private bool _isPicture;
    private readonly Button _showT3 = ActionButton("Show T3");
    private readonly Button _dismiss = ActionButton("Dismiss");

    // Going to look is not an answer, so beside the answers it is a small button up by the request.
    private readonly Button _look = ActionButton("Show T3");
    private readonly TextBlock _themesText = new() { Text = "Change theme", FontSize = 14, TextDecorations = TextDecorations.Underline };
    private readonly Button _themes;
    private readonly Border _text;
    private Scene? _scene;

    public NotificationView()
    {
        Width = Scene.Canvas.Width;
        Height = Scene.Canvas.Height;

        _showT3.Click += (_, _) => ShowT3Requested?.Invoke();
        _look.Click += (_, _) => ShowT3Requested?.Invoke();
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
        _look.Height = 24;
        _look.MinHeight = 0;
        _look.FontSize = 14;
        _look.Padding = new Thickness(12, 0);
        _kind.VerticalAlignment = VerticalAlignment.Center;
        var kickerRow = WithEnd(_kicker, _themes);
        var kindRow = WithEnd(_kind, _look);

        _approve.Click += (_, _) => ApproveOrReadOn();
        _decline.Click += (_, _) => AnswerRequested?.Invoke(false);
        _wake.Tick += (_, _) =>
        {
            _wake.Stop();
            _approve.IsEnabled = _decline.IsEnabled = true;
        };
        _buttons.Children.AddRange([_approve, _decline, _showT3, _dismiss]);

        _bodyArea = new ScrollViewer
        {
            Content = _body,
            Margin = new Thickness(0, 8, 0, 0),
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };

        // Not ScrollChanged, which stays silent when the next request is the same size.
        _bodyArea.LayoutUpdated += (_, _) => CheckReadAll();
        var header = new StackPanel { Spacing = 3, Children = { kickerRow, _title, kindRow } };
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

        // The text scrolls itself. This lets the wheel work over the rest of the pop-up too.
        PointerWheelChanged += (_, e) =>
            _bodyArea.Offset = _bodyArea.Offset.WithY(_bodyArea.Offset.Y - (e.Delta.Y * WheelStep));

        ActualThemeVariantChanged += (_, _) => ApplyScene();
    }

    public event Action? ShowT3Requested;

    public event Action? DismissRequested;

    /// <summary>Raised with true for Approve and false for Decline.</summary>
    public event Action<bool>? AnswerRequested;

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
        _offersAnswers = request.CanApprove;
        _hasReadAll = false;
        _decline.Label = "Decline";
        _decline.ShowsSign = true;
        _approve.IsEnabled = _decline.IsEnabled = false;
        _wake.Stop();
        _wake.Start();
        _bodyArea.Offset = default;
        _body.InvalidateMeasure();
        ApplyScene();
        CheckReadAll();
    }

    /// <summary>Shows only the drawing and these words, for a picture that is not a notification.</summary>
    public void DisplayPicture(string title, string byline, string description, Scene scene)
    {
        _isPicture = true;
        Display(new PendingRequest("picture", "", title, byline, description, false), scene);
        _kicker.IsVisible = _buttons.IsVisible = false;
    }

    public void ShowSending(bool approve)
    {
        _wake.Stop();
        _approve.IsEnabled = _decline.IsEnabled = false;
        var pressed = approve ? _approve : _decline;
        pressed.Label = approve ? "Approving" : "Declining";
        pressed.ShowsSign = false;
    }

    /// <summary>Replaces the answer buttons with a message.</summary>
    public void ShowNotice(string text)
    {
        _offersAnswers = false;
        _body.Text = text;
        _bodyArea.Offset = default;
        ApplyScene();
    }

    // Text that does not fit has to be scrolled through before it can be approved.
    private void ApproveOrReadOn()
    {
        if (_hasReadAll)
        {
            AnswerRequested?.Invoke(true);
        }
        else
        {
            _bodyArea.PageDown();
        }
    }

    private void CheckReadAll()
    {
        if (!_offersAnswers || _hasReadAll)
        {
            return;
        }

        // Nothing is measured until the pop-up has been laid out.
        var isLaidOut = _bodyArea.Viewport.Height > 0 && _body.IsMeasureValid && _body.IsArrangeValid;
        _hasReadAll = isLaidOut && _bodyArea.Offset.Y + _bodyArea.Viewport.Height >= _bodyArea.Extent.Height - 2;
        _approve.Label = _hasReadAll ? "Approve" : "Read more";
        _approve.ShowsSign = _hasReadAll;
        if (_hasReadAll)
        {
            _approve.IsEnabled = false;
            _wake.Stop();
            _wake.Start();
        }
        else
        {
            _approve.IsEnabled = true; // Reading on is always safe.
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
        // A picture cannot be scrolled, so its text is cut to fit. Everything else can be read in full.
        _body.MaxLines = _isPicture ? _scene.BodyMaxLines : 0;
        ArrangeButtons();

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
        foreach (var button in new[] { _approve, _decline, _look, _showT3, _dismiss })
        {
            if (button == _approve || (button == _showT3 && !_offersAnswers))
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

    // Three equal answers, or two when T3 is the only place to answer.
    private void ArrangeButtons()
    {
        _approve.IsVisible = _decline.IsVisible = _look.IsVisible = _offersAnswers;
        _showT3.IsVisible = !_offersAnswers;
        _buttons.ColumnDefinitions = new ColumnDefinitions(_offersAnswers ? "*,8,*,8,*" : "*,12,*");
        Grid.SetColumn(_decline, 2);
        Grid.SetColumn(_dismiss, _offersAnswers ? 4 : 2);
        _dismiss.FontSize = _offersAnswers ? 16 : 18;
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

    private static Grid WithEnd(Control start, Control end)
    {
        end.Margin = new Thickness(10, 0, 0, 0);
        Grid.SetColumn(end, 1);
        return new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Children = { start, end } };
    }

    private static TextBlock Line(double size, FontWeight weight = FontWeight.Medium) => new()
    {
        FontSize = size,
        LineHeight = Math.Round(size * 1.2), // The font's own is too tall for four lines of message.
        FontWeight = weight,
        TextTrimming = TextTrimming.CharacterEllipsis,
    };

    private static Button ActionButton(string text) => Style(new Button { Content = text });

    private static T Style<T>(T button)
        where T : Button
    {
        button.Height = 44;
        button.FontSize = 18;
        button.Padding = new Thickness(4, 0);
        button.FontWeight = FontWeight.SemiBold;
        button.BorderThickness = new Thickness(1);
        button.Cursor = new Cursor(StandardCursorType.Hand);
        button.CornerRadius = new CornerRadius(22);
        button.HorizontalAlignment = HorizontalAlignment.Stretch;
        button.HorizontalContentAlignment = HorizontalAlignment.Center;
        button.VerticalContentAlignment = VerticalAlignment.Center;
        return button;
    }

    /// <summary>A button with a sign as well as a word, so Decline is not mistaken for Dismiss.</summary>
    private sealed class AnswerButton : Button
    {
        private readonly TextBlock _label = new();
        private readonly Avalonia.Controls.Shapes.Path _sign;

        public AnswerButton(string sign)
        {
            Style(this);
            FontSize = 16;
            _sign = new Avalonia.Controls.Shapes.Path
            {
                Data = Geometry.Parse(sign),
                StrokeThickness = 2.4,
                StrokeLineCap = PenLineCap.Round,
                StrokeJoin = PenLineJoin.Round,
                VerticalAlignment = VerticalAlignment.Center,
                [!Avalonia.Controls.Shapes.Shape.StrokeProperty] = _label[!TextBlock.ForegroundProperty],
            };
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 7,
                Children =
                {
                    _sign,
                    _label,
                },
            };
        }

        public bool ShowsSign
        {
            set => _sign.IsVisible = value;
        }

        public string Label
        {
            set
            {
                _label.Text = value;
                AutomationProperties.SetName(this, value);
            }
        }

        protected override Type StyleKeyOverride => typeof(Button);
    }
}

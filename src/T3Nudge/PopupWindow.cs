using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using T3Nudge.Platform;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>
/// Floats a notification in the lower-right corner, or where the user last dragged it.
/// Never takes keyboard focus.
/// </summary>
internal sealed class PopupWindow : Window
{
    private const int ScreenMargin = 16;

    // A click can wobble a little without meaning to move anything.
    private const int DragStart = 5;

    private readonly NotificationView _view = new() { ShowsThemeLink = true };
    private readonly IDesktop _desktop;
    private PopupPlace? _place = Settings.LoadPlace();
    private PixelPoint _target;
    private int _movesLeft;
    private Size _canvas;
    private double _scale = 1;

    // Where the pointer and the pop-up were when the button went down.
    private (PixelPoint Pointer, PixelPoint Window)? _pressed;
    private bool _isDragging;

    public PopupWindow(IDesktop desktop)
    {
        _desktop = desktop;
        Title = "T3 Nudge";
        Width = Scene.Canvas.Width;
        Height = Scene.Canvas.Height;
        CanResize = false;
        Topmost = true;
        ShowActivated = false;
        ShowInTaskbar = false;
        SystemDecorations = SystemDecorations.None;
        WindowStartupLocation = WindowStartupLocation.Manual;
        FontFamily = NotificationView.UiFont;
        Background = Brushes.Transparent;
        TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        Content = new Viewbox { Child = _view };

        _view.ShowT3Requested += () => ShowT3Requested?.Invoke();
        _view.DismissRequested += () => DismissRequested?.Invoke();
        _view.AnswerRequested += approve => AnswerRequested?.Invoke(approve);
        _view.ThemesRequested += () => ThemesRequested?.Invoke();
        PositionChanged += (_, _) => KeepInPlace();

        // Buttons and scroll bars keep their own clicks, so the rest of the pop-up is the handle.
        Cursor = new Cursor(StandardCursorType.SizeAll);
        Styles.Add(new Style(x => x.OfType<ScrollBar>()) { Setters = { new Setter(CursorProperty, Cursor.Default) } });
        PointerPressed += (_, e) => Press(e);
        PointerMoved += (_, e) => Drag(e);
        PointerReleased += (_, _) => Drop();
        PointerCaptureLost += (_, _) => Drop();

        // Alt+F4 and similar dismiss the pop-up. Exit lives in the tray menu.
        Closing += (_, e) =>
        {
            if (e.CloseReason == WindowCloseReason.WindowClosing)
            {
                e.Cancel = true;
                DismissRequested?.Invoke();
            }
        };
    }

    public event Action? ShowT3Requested;

    public event Action? DismissRequested;

    /// <summary>Raised with true for Approve and false for Decline.</summary>
    public event Action<bool>? AnswerRequested;

    public event Action? ThemesRequested;

    /// <summary>Raised after the user drags the pop-up somewhere.</summary>
    public event Action? Moved;

    public void ShowSending(bool approve) => _view.ShowSending(approve);

    /// <summary>Replaces the answer buttons with a message.</summary>
    public void ShowNotice(string text) => _view.ShowNotice(text);

    public void Display(PendingRequest request, Scene scene)
    {
        _view.Display(request, scene);
        _canvas = scene.CanvasSize;
        if (!IsVisible)
        {
            _pressed = null;
            _isDragging = false;
        }

        Place();
        Show();
    }

    /// <summary>Scales the whole pop-up. One on screen changes straight away.</summary>
    public void Resize(PopupSize size)
    {
        _scale = size switch
        {
            PopupSize.Small => 0.65,
            PopupSize.Medium => 0.8,
            _ => 1,
        };
        if (IsVisible)
        {
            Place();
        }
    }

    /// <summary>Forgets where the pop-up was dragged and returns it to the lower-right corner.</summary>
    public void MoveToCorner()
    {
        _place = null;
        Settings.SavePlace(null);
        if (IsVisible)
        {
            Place();
        }
    }

    private void Place()
    {
        Width = _canvas.Width * _scale;
        Height = _canvas.Height * _scale;
        if (!_isDragging && TargetScreen() is { } screen)
        {
            var area = screen.WorkingArea;
            _target = _place?.In(area, PixelSize.FromSize(new Size(Width, Height), screen.Scaling)) ?? new PixelPoint(
                area.Right - (int)((Width + ScreenMargin) * screen.Scaling),
                area.Bottom - (int)((Height + ScreenMargin) * screen.Scaling));
            _movesLeft = 3;
            Position = _target;
        }
    }

    private void Press(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _pressed = (PointerOnScreen(e), Position);
            e.Pointer.Capture(this);
        }
    }

    private void Drag(PointerEventArgs e)
    {
        if (_pressed is not { } start)
        {
            return;
        }

        var moved = PointerOnScreen(e) - start.Pointer;
        _isDragging |= Math.Abs(moved.X) >= DragStart || Math.Abs(moved.Y) >= DragStart;
        if (_isDragging)
        {
            Position = start.Window + moved;
        }
    }

    private void Drop()
    {
        _pressed = null;
        if (!_isDragging)
        {
            return;
        }

        _isDragging = false;
        var popup = new PixelRect(Position, PixelSize.FromSize(new Size(Width, Height), RenderScaling));
        if ((Screens.ScreenFromPoint(popup.Center) ?? TargetScreen()) is not { } screen)
        {
            return;
        }

        _place = PopupPlace.Of(popup, screen.WorkingArea);
        Settings.SavePlace(_place);
        Place(); // Back inside if it was left hanging off the edge.
        Moved?.Invoke();
    }

    // The desktop's answer does not shift as the pop-up moves under the pointer.
    private PixelPoint PointerOnScreen(PointerEventArgs e) => _desktop.CursorPosition() ?? this.PointToScreen(e.GetPosition(this));

    private Screen? TargetScreen()
    {
        // Nothing is found here if that screen has since been unplugged.
        if (_place is { } place && Screens.ScreenFromPoint(place.Center) is { } chosen)
        {
            return chosen;
        }

        if (_desktop.CursorPosition() is { } cursor && Screens.ScreenFromPoint(cursor) is { } atCursor)
        {
            return atCursor;
        }

        // Linux does not always mark a screen as primary.
        return Screens.Primary ?? Screens.All.FirstOrDefault();
    }

    // Linux window managers may place a new window themselves, ignoring the position
    // it asked for. Move it back, but give up rather than fight a manager that insists.
    private void KeepInPlace()
    {
        if (!_isDragging && Position != _target && _movesLeft-- > 0)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (!_isDragging)
                {
                    Position = _target;
                }
            });
        }
    }
}

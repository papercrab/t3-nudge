using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using T3Nudge.Platform;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Floats a notification in the lower-right corner. Never takes keyboard focus.</summary>
internal sealed class PopupWindow : Window
{
    private const int ScreenMargin = 16;

    private readonly NotificationView _view = new() { ShowsThemeLink = true };
    private readonly IDesktop _desktop;
    private PixelPoint _corner;
    private int _movesLeft;
    private Size _canvas;
    private double _scale = 1;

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
        _view.ApproveRequested += () => ApproveRequested?.Invoke();
        _view.ThemesRequested += () => ThemesRequested?.Invoke();
        PositionChanged += (_, _) => KeepInCorner();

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

    public event Action? ApproveRequested;

    public event Action? ThemesRequested;

    public void ShowApproving() => _view.ShowApproving();

    /// <summary>Replaces the Approve button with a message.</summary>
    public void ShowNotice(string text) => _view.ShowNotice(text);

    public void Display(PendingRequest request, Scene scene)
    {
        _view.Display(request, scene);
        _canvas = scene.CanvasSize;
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

    private void Place()
    {
        Width = _canvas.Width * _scale;
        Height = _canvas.Height * _scale;
        if (TargetScreen() is { } screen)
        {
            var area = screen.WorkingArea;
            _corner = new PixelPoint(
                area.Right - (int)((Width + ScreenMargin) * screen.Scaling),
                area.Bottom - (int)((Height + ScreenMargin) * screen.Scaling));
            _movesLeft = 3;
            Position = _corner;
        }
    }

    private Screen? TargetScreen()
    {
        if (_desktop.CursorPosition() is { } cursor && Screens.ScreenFromPoint(cursor) is { } atCursor)
        {
            return atCursor;
        }

        // Linux does not always mark a screen as primary.
        return Screens.Primary ?? Screens.All.FirstOrDefault();
    }

    // Linux window managers may place a new window themselves, ignoring the position
    // it asked for. Move it back, but give up rather than fight a manager that insists.
    private void KeepInCorner()
    {
        if (Position != _corner && _movesLeft-- > 0)
        {
            Dispatcher.UIThread.Post(() => Position = _corner);
        }
    }
}

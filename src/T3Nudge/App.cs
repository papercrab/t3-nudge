using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using T3Nudge.Platform;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Owns the tray icon and decides when the pop-up is shown.</summary>
internal sealed class App : Application
{
    private const string DemoId = "demo";

    private readonly IDesktop _desktop = Desktop.Create();
    private readonly HashSet<string> _dismissed = [];
    private readonly Dictionary<ThemeId, NativeMenuItem> _themeItems = [];
    private readonly WindowIcon _icon = new(AssetLoader.Open(new Uri("avares://T3Nudge/Assets/icon.ico")));
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2.5) };
    private PopupWindow _popup = null!;
    private TrayIcon _tray = null!;
    private ThemeWindow? _themeWindow;
    private NativeMenuItem _startAtLogin = null!;
    private ThemeId _theme = Settings.Load<ThemeId>();
    private PendingRequest? _shown;
    private int _demos;

    private string? CurrentId => _shown?.Id;

    public override void Initialize()
    {
        Name = "T3 Nudge";
        Styles.Add(new FluentTheme());
        RequestedThemeVariant = T3Theme.Variant(Settings.Load<Appearance>());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Autostart.ApplySaved();

        _popup = new PopupWindow(_desktop);
        _popup.Resize(Settings.Load<PopupSize>());
        _popup.ShowT3Requested += _desktop.ShowT3;
        _popup.DismissRequested += Dismiss;
        _popup.ThemesRequested += OpenThemes;

        _tray = new TrayIcon
        {
            Icon = _icon,
            ToolTipText = "T3 Nudge",
            Menu = CreateMenu(),
            IsVisible = true,
        };
        _tray.Clicked += (_, _) => OpenThemes();
        TrayIcon.SetIcons(this, [_tray]);

        _timer.Tick += (_, _) => Poll();
        _timer.Start();
        Poll();
        if (Program.ShowDemo)
        {
            DisplayDemo();
        }

        if (!Program.InBackground)
        {
            OpenThemes();
        }

        _ = SingleInstance.ListenAsync(() => Dispatcher.UIThread.Post(OpenThemes));

        base.OnFrameworkInitializationCompleted();
    }

    private NativeMenu CreateMenu()
    {
        var themes = new NativeMenu();
        foreach (var id in ThemeCatalog.All)
        {
            var item = new NativeMenuItem(ThemeCatalog.Get(id).Name) { ToggleType = NativeMenuItemToggleType.Radio };
            item.Click += (_, _) => ChooseTheme(id);
            _themeItems[id] = item;
            themes.Add(item);
        }

        _startAtLogin = new NativeMenuItem("Start when I sign in")
        {
            ToggleType = NativeMenuItemToggleType.CheckBox,
            IsChecked = Autostart.IsEnabled,
        };
        _startAtLogin.Click += (_, _) =>
        {
            Autostart.Set(!Autostart.IsEnabled);
            _startAtLogin.IsChecked = Autostart.IsEnabled;
        };

        MarkTheme(_theme);
        return
        [
            Item("Open T3 Nudge", OpenThemes),
            new NativeMenuItem("Quick theme") { Menu = themes },
            new NativeMenuItemSeparator(),
            Item("Show a test pop-up", DisplayDemo),
            Item("Show pending again", ShowPendingAgain),
            _startAtLogin,
            new NativeMenuItemSeparator(),
            Item("Exit", () => ((IClassicDesktopStyleApplicationLifetime)ApplicationLifetime!).Shutdown()),
        ];
    }

    private void OpenThemes()
    {
        if (_themeWindow is not null)
        {
            if (_themeWindow.WindowState == WindowState.Minimized)
            {
                _themeWindow.WindowState = WindowState.Normal;
            }

            _themeWindow.Activate();
            return;
        }

        _themeWindow = new ThemeWindow(_theme, Settings.Load<Appearance>(), Settings.Load<PopupSize>(), _icon);
        _themeWindow.ThemeChosen += ChooseTheme;
        _themeWindow.AppearanceChosen += ChooseAppearance;
        _themeWindow.SizeChosen += ChooseSize;
        _themeWindow.TestRequested += DisplayDemo;
        _themeWindow.Closed += (_, _) => _themeWindow = null;
        _themeWindow.Show();
    }

    private void ChooseTheme(ThemeId id)
    {
        MarkTheme(id);
        if (id == _theme)
        {
            return;
        }

        _theme = id;
        Settings.Save(id);
        _themeWindow?.Select(id);
        if (_shown is { } request)
        {
            Display(request);
        }
    }

    private void MarkTheme(ThemeId theme)
    {
        foreach (var (id, item) in _themeItems)
        {
            item.IsChecked = id == theme;
        }
    }

    private void ChooseAppearance(Appearance value)
    {
        RequestedThemeVariant = T3Theme.Variant(value);
        Settings.Save(value);
    }

    private void ChooseSize(PopupSize value)
    {
        Settings.Save(value);
        _popup.Resize(value);
        if (_shown is null)
        {
            DisplayDemo(); // Something to judge the size by.
        }
    }

    private static NativeMenuItem Item(string text, Action action)
    {
        var item = new NativeMenuItem(text);
        item.Click += (_, _) => action();
        return item;
    }

    private void Poll()
    {
        List<PendingRequest> pending;
        try
        {
            pending = PendingRequestReader.Read(Program.DatabasePath);
        }
        catch (Exception)
        {
            // T3 may be missing, updating, or holding the database. Try again next tick.
            _tray.ToolTipText = "T3 Nudge | unavailable, retrying";
            if (CurrentId != DemoId)
            {
                Hide();
            }

            return;
        }

        _tray.ToolTipText = $"T3 Nudge | {pending.Count} pending";
        _dismissed.RemoveWhere(id => pending.All(request => request.Id != id));

        if (_desktop.IsT3Focused())
        {
            Hide();
            return;
        }

        if (CurrentId == DemoId)
        {
            return;
        }

        var next = pending.Find(request => request.Id == CurrentId)
            ?? pending.Find(request => !_dismissed.Contains(request.Id));
        if (next is not null)
        {
            if (next.Id != CurrentId)
            {
                Display(next);
            }

            return;
        }

        Hide();
    }

    // Each test shows the next kind of request, so the user can see them all. It is
    // labeled as a test so nobody goes looking for it in T3.
    private void DisplayDemo()
    {
        var message = RequestMessage.Samples[_demos++ % RequestMessage.Samples.Count];
        Display(new(DemoId, "Test, nothing to review", message.Headline, $"Example: {message.Body}"));
    }

    private void Display(PendingRequest request)
    {
        _shown = request;
        _popup.Display(request, ThemeCatalog.Get(_theme).Next());
    }

    private void Hide()
    {
        _shown = null;
        _popup.Hide();
    }

    private void Dismiss()
    {
        if (CurrentId is not null && CurrentId != DemoId)
        {
            _dismissed.Add(CurrentId);
        }

        Hide();
        Poll();
    }

    private void ShowPendingAgain()
    {
        _dismissed.Clear();
        Hide();
        Poll();
    }
}

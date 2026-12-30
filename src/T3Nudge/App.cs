using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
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
    private readonly Dictionary<string, NativeMenuItem> _themeItems = [];
    private readonly NativeMenu _themeMenu = new();
    private readonly WindowIcon _icon = new(AssetLoader.Open(new Uri("avares://T3Nudge/Assets/icon.ico")));
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2.5) };
    private PopupWindow _popup = null!;
    private TrayIcon _tray = null!;
    private ThemeWindow? _themeWindow;
    private NativeMenuItem _startAtLogin = null!;
    private string _theme = Settings.LoadTheme();
    private ApproveButton _approveButton = Settings.Load<ApproveButton>();
    private bool _isAnswering;
    private PendingRequest? _shown;
    private int _demos;

    private string? CurrentId => _shown?.Id;

    public override void Initialize()
    {
        Name = "T3 Nudge";
        Styles.Add(Ui.Theme());
        Resources = Ui.Colors();
        RequestedThemeVariant = T3Theme.Variant(Settings.Load<Appearance>());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Autostart.ApplySaved();
        PopupFonts.Load();

        _popup = new PopupWindow(_desktop);
        _popup.Resize(Settings.Load<PopupSize>());
        _popup.ShowT3Requested += _desktop.ShowT3;
        _popup.DismissRequested += Dismiss;
        _popup.AnswerRequested += Answer;
        _popup.ThemesRequested += OpenThemes;
        _popup.Moved += () => _themeWindow?.ShowPlace();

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
        ListThemesInMenu();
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

        return
        [
            Item("Open T3 Nudge", OpenThemes),
            new NativeMenuItem("Quick theme") { Menu = _themeMenu },
            new NativeMenuItemSeparator(),
            Item("Show a test pop-up", DisplayDemo),
            Item("Show pending again", ShowPendingAgain),
            _startAtLogin,
            new NativeMenuItemSeparator(),
            Item("Exit", () => ((IClassicDesktopStyleApplicationLifetime)ApplicationLifetime!).Shutdown()),
        ];
    }

    private void ListThemesInMenu()
    {
        _themeMenu.Items.Clear();
        _themeItems.Clear();
        foreach (var id in ThemeCatalog.All)
        {
            var item = new NativeMenuItem(ThemeCatalog.Get(id).Name) { ToggleType = NativeMenuItemToggleType.Radio };
            item.Click += (_, _) => ChooseTheme(id);
            _themeItems[id] = item;
            _themeMenu.Add(item);
        }

        MarkTheme(_theme);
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

        _themeWindow = new ThemeWindow(_theme, Settings.Load<Appearance>(), Settings.Load<PopupSize>(), _approveButton, _icon);
        _themeWindow.ThemeChosen += ChooseTheme;
        _themeWindow.AppearanceChosen += ChooseAppearance;
        _themeWindow.SizeChosen += ChooseSize;
        _themeWindow.TestRequested += DisplayDemo;
        _themeWindow.CornerRequested += MoveToCorner;
        _themeWindow.ApproveButtonChosen += ChooseApproveButton;
        _themeWindow.ThemesChanged += UseChangedThemes;
        _themeWindow.FontChanged += () => UseChangedThemes(_theme);
        _themeWindow.Closed += (_, _) => _themeWindow = null;
        _themeWindow.Show();
    }

    private void UseChangedThemes(string selected)
    {
        _theme = selected;
        Settings.SaveTheme(selected);
        ListThemesInMenu();
        _themeWindow?.ListThemes(selected);
        if (_shown is { } request)
        {
            Display(request);
        }
    }

    private void ChooseApproveButton(ApproveButton value)
    {
        _approveButton = value;
        Settings.Save(value);
        if (_shown is { } request)
        {
            Display(request);
        }
    }

    private void ChooseTheme(string id)
    {
        MarkTheme(id);
        if (id == _theme)
        {
            return;
        }

        _theme = id;
        Settings.SaveTheme(id);
        _themeWindow?.Select(id);
        if (_shown is { } request)
        {
            Display(request);
        }
    }

    private void MarkTheme(string theme)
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

    private void MoveToCorner()
    {
        _popup.MoveToCorner();
        _themeWindow?.ShowPlace();
        if (_shown is null)
        {
            DisplayDemo(); // Shows where it went.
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
        Display(new(DemoId, "", "Test, nothing to review", message.Headline, $"Example: {message.Body}", message.CanApprove));
    }

    private void Display(PendingRequest request)
    {
        _shown = request;
        _isAnswering = false;
        // With --db, the requests are not from the T3 that would get the answer.
        var canApprove = request.CanApprove
            && _approveButton == ApproveButton.Shown
            && (request.Id == DemoId || Program.DatabasePath == PendingRequestReader.DefaultDatabasePath);
        _popup.Display(request with { CanApprove = canApprove }, ThemeCatalog.Get(_theme).Next());
    }

    private void Hide()
    {
        _shown = null;
        _popup.Hide();
    }

    private async void Answer(bool approve)
    {
        if (_shown is not { } request || _isAnswering)
        {
            return;
        }

        if (request.Id == DemoId)
        {
            _popup.ShowNotice($"It works. This was only a test, so nothing was {(approve ? "approved" : "declined")}.");
            return;
        }

        _isAnswering = true;
        _popup.ShowSending(approve);
        var problem = await T3Responder.AnswerAsync(request, approve);
        if (problem is null)
        {
            _dismissed.Add(request.Id); // T3 can take a moment to mark it as answered.
        }

        // The pop-up may have moved on while T3 was answering.
        if (_shown?.Id != request.Id)
        {
            return;
        }

        _isAnswering = false;
        if (problem is not null)
        {
            _popup.ShowNotice($"Not {(approve ? "approved" : "declined")}. {problem} Click Show T3 to answer there.");
            return;
        }

        Hide();
        Poll();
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

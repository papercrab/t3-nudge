using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>The first page: the slideshow, the pop-up's settings and every theme.</summary>
internal sealed class HomePage : UserControl
{
    private const double CardWidth = 303;

    private readonly Dictionary<string, RadioButton> _cards = [];
    private readonly Dictionary<string, CheckBox> _ticks = [];
    private readonly WrapPanel _mine = Cards();
    private readonly WrapPanel _builtIn = Cards();
    private readonly StackPanel _empty;
    private readonly WrapPanel _pickBar;
    private readonly Button _select;
    private readonly Button _delete;
    private readonly Button _collect;
    private readonly TextBlock _picked = Ui.Text("", 15, FontWeight.SemiBold);
    private readonly TextBlock _said = Ui.Text("", 15, FontWeight.Medium);
    private readonly Border _message;
    private readonly Slideshow _slides = new();
    private bool _isPicking;
    private bool _askedToDelete;

    public HomePage(string theme, Appearance appearance, PopupSize size, ApproveButton approve)
    {
        _slides.BuiltInChosen += id => ThemeChosen?.Invoke(id);
        _slides.CommunityThemeChosen += chosen => CommunityThemeChosen?.Invoke(chosen);
        _slides.LinkRequested += link => LinkRequested?.Invoke(link);

        _message = Ui.Panel(_said, 14);
        _message.Margin = new Thickness(8, 0);
        _message.IsVisible = false;
        AutomationProperties.SetLiveSetting(_said, AutomationLiveSetting.Polite);

        _select = Ui.Button("Select", () => Pick(true));
        _delete = Ui.Button("Delete", DeletePicked);
        _collect = Ui.Button("Make a collection", () => CollectionRequested?.Invoke(Picked()));
        _picked.VerticalAlignment = VerticalAlignment.Center;
        _pickBar = Ui.Row(_picked, _collect, _delete, Ui.Button("Done", () => Pick(false)));
        _pickBar.Margin = new Thickness(8, 0);
        _empty = new StackPanel
        {
            Margin = new Thickness(8, 0),
            Children = { Ui.Note("Themes you make or add will show up here.") },
        };

        var make = Ui.Row(
            Ui.Button("Make your own theme", () => MakeRequested?.Invoke(), main: true),
            Ui.Button("Add a theme file", () => AddFileRequested?.Invoke()),
            _select);
        make.Margin = new Thickness(8, 0);

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(20, 20, 20, 32),
                Spacing = 16,
                Children =
                {
                    Heading("Make it yours", "Pick how T3 Nudge looks when T3 Code needs you.", 30),
                    _message,
                    Inset(_slides),
                    Inset(PopupSettings(appearance, size, approve)),
                    Heading("Your themes", "Made by you, or shared with you."),
                    make,
                    _pickBar,
                    _empty,
                    _mine,
                    Heading("Ready-made themes", "Click one to use it."),
                    _builtIn,
                },
            },
        };
        ListThemes(theme);
    }

    public event Action<string>? ThemeChosen;

    public event Action<CustomTheme>? CommunityThemeChosen;

    public event Action? MakeRequested;

    public event Action<string>? EditRequested;

    public event Action<IReadOnlyList<string>>? DeleteRequested;

    public event Action<IReadOnlyList<string>>? CollectionRequested;

    public event Action? AddFileRequested;

    public event Action<string>? SaveFileRequested;

    public event Action<string>? CopyRequested;

    /// <summary>Raised to share a theme with everyone.</summary>
    public event Action<string>? PostRequested;

    public event Action<Uri>? LinkRequested;

    public event Action<ApproveButton>? ApproveButtonChosen;

    public event Action<Appearance>? AppearanceChosen;

    public event Action<PopupSize>? SizeChosen;

    public event Action? TestRequested;

    /// <summary>Shows a short message at the top.</summary>
    public void Say(string text)
    {
        _said.Text = text;
        _message.IsVisible = true;
        _message.BringIntoView();
    }

    public void Select(string id) => _cards[id].IsChecked = true;

    public void ListThemes(string selected)
    {
        _cards.Clear();
        _ticks.Clear();
        Fill(_mine, ThemeCatalog.CustomIds, selected);
        Fill(_builtIn, ThemeCatalog.BuiltInIds, selected);
        _slides.ShowFeatured();
        Pick(false);
    }

    private static WrapPanel Cards() => new() { ItemSpacing = 16, LineSpacing = 16, Margin = new Thickness(8, 0) };

    private static Control Inset(Control child)
    {
        child.Margin = new Thickness(8, 0);
        return child;
    }

    private static StackPanel Heading(string title, string about, double size = 22) => new()
    {
        Margin = new Thickness(8, size > 22 ? 0 : 12, 8, 0),
        Spacing = 2,
        Children = { Ui.Text(title, size, FontWeight.Bold), Ui.Note(about, 15) },
    };

    // Not Click, which screen readers do not raise when they select an option.
    private static void OnChosen(RadioButton option, Action chosen) => option.IsCheckedChanged += (_, _) =>
    {
        if (option.IsChecked == true)
        {
            chosen();
        }
    };

    private static StackPanel Choices<T>(string label, IEnumerable<T> values, T selected, Func<T, string> name, Action<T> chosen)
        where T : struct, Enum
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
        foreach (var value in values)
        {
            var option = new RadioButton
            {
                Content = name(value),
                GroupName = label,
                FontSize = 15,
                MinWidth = 0,
                IsChecked = EqualityComparer<T>.Default.Equals(value, selected),
            };
            OnChosen(option, () => chosen(value));
            row.Children.Add(option);
        }

        return new StackPanel { Spacing = 2, Children = { Ui.Text(label, 14, FontWeight.SemiBold), row } };
    }

    private Border PopupSettings(Appearance appearance, PopupSize size, ApproveButton approve)
    {
        var approveBox = new CheckBox { Content = "Show the Approve button", FontSize = 15, IsChecked = approve == ApproveButton.Shown };
        approveBox.IsCheckedChanged += (_, _) =>
            ApproveButtonChosen?.Invoke(approveBox.IsChecked == true ? ApproveButton.Shown : ApproveButton.Hidden);
        return Ui.Panel(new WrapPanel
        {
            ItemSpacing = 28,
            LineSpacing = 14,
            Children =
            {
                Choices("Size", [PopupSize.Small, PopupSize.Medium, PopupSize.Large], size, value => value.ToString(), value => SizeChosen?.Invoke(value)),
                Choices("Light or dark", Enum.GetValues<Appearance>(), appearance, value => value == Appearance.System ? "Automatic" : value.ToString(), value => AppearanceChosen?.Invoke(value)),
                new StackPanel { Spacing = 2, Children = { Ui.Text("Buttons", 14, FontWeight.SemiBold), approveBox } },
                Ui.Button("Try it out", () => TestRequested?.Invoke()),
            },
        });
    }

    private void Fill(WrapPanel panel, IEnumerable<string> ids, string selected)
    {
        panel.Children.Clear();
        foreach (var id in ids)
        {
            panel.Children.Add(Card(id, id == selected));
        }
    }

    private Control Card(string id, bool selected)
    {
        var theme = ThemeCatalog.Get(id);
        var custom = ThemeCatalog.GetCustom(id);
        var inUse = Ui.Text("✓ In use", 13, FontWeight.SemiBold);
        DockPanel.SetDock(inUse, Dock.Right);
        var about = Ui.Note(theme.Description, 13.5);
        about.MaxLines = 2;
        about.MinHeight = 36;
        about.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = new StackPanel
        {
            Spacing = 3,
            Children =
            {
                new DockPanel { Children = { inUse, new TextBlock { Text = theme.Name, FontSize = 17, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis } } },
                about,
            },
        };
        if (custom is not null)
        {
            var byline = Ui.Note(Ui.Byline(custom.Credit, custom.Collection), 13);
            byline.MaxLines = 1;
            byline.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Children.Add(byline);
        }

        var option = new RadioButton
        {
            GroupName = "theme",
            IsChecked = selected,
            Width = CardWidth,
            Cursor = new Cursor(StandardCursorType.Hand),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Content = new StackPanel { Spacing = 12, Children = { new Viewbox { Height = 176, Child = Ui.Preview(theme.Next()) }, words } },
        };
        AutomationProperties.SetName(option, $"{theme.Name}. {theme.Description}");
        option.Template = new FuncControlTemplate<RadioButton>((button, _) =>
        {
            var card = Ui.Panel(new ContentPresenter { [!ContentPresenter.ContentProperty] = button[!ContentControl.ContentProperty] }, 14);
            card.BorderThickness = new Thickness(2);
            void Paint()
            {
                inUse.IsVisible = button.IsChecked == true;
                Ui.Outline(card, button.IsChecked == true || button.IsPointerOver);
            }

            button.PropertyChanged += (_, change) =>
            {
                if (change.Property == RadioButton.IsCheckedProperty || change.Property == IsPointerOverProperty)
                {
                    Paint();
                }
            };
            Paint();
            return card;
        });
        OnChosen(option, () => ThemeChosen?.Invoke(id));
        _cards[id] = option;
        if (custom is null)
        {
            return option;
        }

        var tick = new CheckBox { Content = $"Select {theme.Name}", FontSize = 14, IsVisible = false };
        tick.IsCheckedChanged += (_, _) => CountPicked();
        _ticks[id] = tick;
        return new StackPanel { Width = CardWidth, Spacing = 6, Children = { tick, option, CardButtons(id, theme.Name) } };
    }

    private WrapPanel CardButtons(string id, string name)
    {
        var share = new Button
        {
            Content = "Share",
            Flyout = new MenuFlyout
            {
                Items =
                {
                    Item("Share with everyone…", () => PostRequested?.Invoke(id)),
                    Item("Save a file to send…", () => SaveFileRequested?.Invoke(id)),
                    Item("Copy to paste in a message", () => CopyRequested?.Invoke(id)),
                },
            },
        };
        var asked = false;
        var delete = new Button { Content = "Delete" };
        delete.Click += (_, _) =>
        {
            if (asked)
            {
                DeleteRequested?.Invoke([id]);
                return;
            }

            asked = true;
            delete.Content = "Delete for good?";
        };
        delete.LostFocus += (_, _) =>
        {
            asked = false;
            delete.Content = "Delete";
        };
        var edit = new Button { Content = "Edit" };
        edit.Click += (_, _) => EditRequested?.Invoke(id);
        foreach (var (button, action) in new[] { (edit, "Edit"), (share, "Share"), (delete, "Delete") })
        {
            button.FontSize = 13.5;
            button.CornerRadius = new CornerRadius(9);
            AutomationProperties.SetHelpText(button, $"{action} {name}");
        }

        return new WrapPanel { ItemSpacing = 6, LineSpacing = 6, Children = { edit, share, delete } };
    }

    private static MenuItem Item(string text, Action clicked)
    {
        var item = new MenuItem { Header = text };
        item.Click += (_, _) => clicked();
        return item;
    }

    private void Pick(bool picking)
    {
        _isPicking = picking;
        _empty.IsVisible = _ticks.Count == 0;
        _mine.IsVisible = _ticks.Count > 0;
        _select.IsVisible = _ticks.Count > 0 && !picking;
        _pickBar.IsVisible = picking;
        foreach (var tick in _ticks.Values)
        {
            tick.IsVisible = picking;
            tick.IsChecked = false;
        }

        CountPicked();
    }

    private List<string> Picked() => _ticks.Where(tick => tick.Value.IsChecked == true).Select(tick => tick.Key).ToList();

    private void CountPicked()
    {
        var count = Picked().Count;
        _askedToDelete = false;
        _picked.Text = count switch { 0 => "Tick the themes you want", 1 => "1 theme selected", _ => $"{count} themes selected" };
        _delete.Content = "Delete";
        _delete.IsEnabled = _collect.IsEnabled = _isPicking && count > 0;
    }

    private void DeletePicked()
    {
        var ids = Picked();
        if (_askedToDelete)
        {
            DeleteRequested?.Invoke(ids);
            return;
        }

        _askedToDelete = true;
        _delete.Content = ids.Count == 1 ? "Delete 1 theme for good?" : $"Delete {ids.Count} themes for good?";
    }
}

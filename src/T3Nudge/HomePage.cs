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
    private readonly Slideshow _slides;
    private readonly Border _current = Ui.Panel(new Panel());
    private readonly ComboBox _font = new() { MinWidth = 230, FontSize = 16 };
    private readonly Button _removeFont;
    private readonly Button _corner;
    private bool _isListingFonts;
    private bool _isPicking;
    private bool _askedToDelete;

    public HomePage(string theme, Appearance appearance, PopupSize size, ApproveButton approve)
    {
        _slides = new Slideshow(theme);
        _slides.BuiltInChosen += id => ThemeChosen?.Invoke(id);
        _slides.CommunityThemeChosen += chosen => CommunityThemeChosen?.Invoke(chosen);
        _slides.LinkRequested += link => LinkRequested?.Invoke(link);

        _removeFont = Ui.Button("Remove this font", () => RemoveFontRequested?.Invoke(PopupFonts.Current));
        _corner = Ui.Button("Move it back to the corner", () => CornerRequested?.Invoke());
        ShowPlace();
        _message = Ui.Panel(_said, 14);
        _message.Margin = new Thickness(8, 0);
        _message.IsVisible = false;
        AutomationProperties.SetLiveSetting(_said, AutomationLiveSetting.Polite);

        _select = Ui.Button("Select several", () => Pick(true));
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
                    Inset(Masthead()),
                    _message,
                    Inset(_current),
                    Inset(_slides),
                    Inset(PopupSettings(appearance, size, approve)),
                    Heading("Your themes", "Made by you, or shared with you."),
                    make,
                    _pickBar,
                    _empty,
                    _mine,
                    Heading("Ready-made themes", "Click one to use it."),
                    _builtIn,
                    Inset(new Hatching()),
                    Inset(Ui.Note("Free and open source. Unofficial: not made or endorsed by T3 Tools, Inc.", 13.5)),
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

    public event Action? CornerRequested;

    public event Action<PopupFont>? FontChosen;

    public event Action? AddFontRequested;

    public event Action<PopupFont>? RemoveFontRequested;

    /// <summary>Shows a short message at the top.</summary>
    public void Say(string text)
    {
        _said.Text = text;
        _message.IsVisible = true;
        _message.BringIntoView();
    }

    /// <summary>Lists the fonts again after one is added, removed or chosen.</summary>
    public void ListFonts()
    {
        _isListingFonts = true;
        _font.ItemsSource = PopupFonts.All;
        _font.SelectedItem = PopupFonts.All.FirstOrDefault(font => font.Name == PopupFonts.Current.Name && font.IsAdded == PopupFonts.Current.IsAdded);
        _removeFont.IsVisible = PopupFonts.Current.IsAdded;
        _isListingFonts = false;
    }

    /// <summary>Offers the way back to the corner only if the pop-up was moved.</summary>
    public void ShowPlace() => _corner.IsVisible = Settings.LoadPlace() is not null;

    public void Select(string id)
    {
        _cards[id].IsChecked = true;
        ShowCurrent(id);
    }

    public void ListThemes(string selected)
    {
        _cards.Clear();
        _ticks.Clear();
        Fill(_mine, ThemeCatalog.CustomIds, selected);
        Fill(_builtIn, ThemeCatalog.BuiltInIds, selected);
        _slides.ShowFeatured();
        ShowCurrent(selected);
        Pick(false);
    }

    // Says at the top which theme the pop-ups use, so nobody has to look for the marked card.
    private void ShowCurrent(string id)
    {
        var theme = ThemeCatalog.Get(id);
        _slides.ShowCurrent(id);
        _current.Child = new WrapPanel
        {
            ItemSpacing = 24,
            LineSpacing = 12,
            Children =
            {
                new Viewbox { Width = 190, Height = 137, Child = Ui.Preview(theme.Next()) },
                new StackPanel
                {
                    Spacing = 6,
                    MaxWidth = 560,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { Ui.InUse(), Ui.Title(theme.Name, 30), Ui.Note(theme.Description, 15) },
                },
            },
        };
        AutomationProperties.SetName(_current, $"In use now: {theme.Name}");
    }

    private static WrapPanel Cards() => new() { ItemSpacing = 16, LineSpacing = 16, Margin = new Thickness(8, 0) };

    private static Control Inset(Control child)
    {
        child.Margin = new Thickness(8, 0);
        return child;
    }

    private static StackPanel Masthead()
    {
        var crab = new CrabMark { Width = 128, Height = 128 };
        var words = new StackPanel
        {
            Spacing = 4,
            MaxWidth = 620,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { Ui.Title("T3 Nudge", 46), Ui.Text("It pops up when T3 Code is waiting on you. Pick how it looks.", 17), Ui.MadeBy() },
        };
        return new StackPanel
        {
            Spacing = 18,
            Children = { new WrapPanel { ItemSpacing = 24, LineSpacing = 8, Children = { crab, words } }, new Hatching() },
        };
    }

    private static StackPanel Heading(string title, string about) => new()
    {
        Margin = new Thickness(8, 16, 8, 0),
        Spacing = 2,
        Children = { Ui.Title(title, 26), Ui.Note(about, 15) },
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
        var approveBox = new CheckBox { Content = "Show Approve and Decline", FontSize = 15, IsChecked = approve == ApproveButton.Shown };
        approveBox.IsCheckedChanged += (_, _) =>
            ApproveButtonChosen?.Invoke(approveBox.IsChecked == true ? ApproveButton.Shown : ApproveButton.Hidden);
        var looks = new WrapPanel
        {
            ItemSpacing = 28,
            LineSpacing = 14,
            Children =
            {
                Choices("Size", [PopupSize.Small, PopupSize.Medium, PopupSize.Large], size, value => value.ToString(), value => SizeChosen?.Invoke(value)),
                Choices("Light or dark", Enum.GetValues<Appearance>(), appearance, value => value == Appearance.System ? "Automatic" : value.ToString(), value => AppearanceChosen?.Invoke(value)),
                new StackPanel { Spacing = 2, Children = { Ui.Text("Buttons", 14, FontWeight.SemiBold), approveBox } },
            },
        };

        _font.ItemTemplate = new FuncDataTemplate<PopupFont>((font, _) => new TextBlock { Text = font?.Name, FontFamily = font?.Family ?? NotificationView.UiFont, FontSize = 16 });
        AutomationProperties.SetName(_font, "Font");
        _font.SelectionChanged += (_, _) =>
        {
            if (!_isListingFonts && _font.SelectedItem is PopupFont font)
            {
                FontChosen?.Invoke(font);
            }
        };
        ListFonts();
        var fonts = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                Ui.Text("Font", 14, FontWeight.SemiBold),
                Ui.Row(_font, Ui.Button("Add your own font", () => AddFontRequested?.Invoke()), _removeFont),
                Ui.Note("For your pop-ups. Fonts you add stay on this computer.", 13.5),
            },
        };
        var test = Ui.Button("Try it out", () => TestRequested?.Invoke(), main: true);
        var place = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                Ui.Row(test, _corner),
                Ui.Note("Drag the pop-up to move it. It comes back to the same spot next time.", 13.5),
            },
        };
        return Ui.Panel(new StackPanel { Spacing = 18, Children = { looks, fonts, place } });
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
        var inUse = Ui.InUse();
        var about = Ui.Note(theme.Description, 13.5);
        about.MaxLines = 2;
        about.MinHeight = 36;
        about.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = new StackPanel
        {
            Spacing = 3,
            Children =
            {
                new TextBlock { Text = theme.Name, FontSize = 17, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis },
                about,
            },
        };
        if (custom is not null)
        {
            var byline = Ui.Note(Ui.Byline(custom.Credit, custom.Collection, custom.Pictures.Count), 13);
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
            Content = new StackPanel { Spacing = 12, Children = { new Viewbox { Height = 176, Margin = new Thickness(0, 20, 0, 0), Child = Ui.Preview(theme.Next()) }, words } },
        };
        AutomationProperties.SetName(option, $"{theme.Name}. {theme.Description}");
        option.Template = new FuncControlTemplate<RadioButton>((button, _) =>
        {
            var content = new ContentPresenter { [!ContentPresenter.ContentProperty] = button[!ContentControl.ContentProperty], Margin = new Thickness(13) };
            var card = Ui.Panel(new Panel { Children = { content, inUse } }, 0);
            card.BorderThickness = new Thickness(3);
            void Paint()
            {
                inUse.IsVisible = button.IsChecked == true;
                Ui.Outline(card, button.IsChecked == true, button.IsPointerOver);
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

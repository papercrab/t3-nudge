using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Lets the user pick a theme from live previews. Choices apply immediately.</summary>
internal sealed class ThemeWindow : Window
{
    private static readonly PendingRequest Sample = new(
        "sample", "Your project", RequestMessage.Samples[0].Headline, RequestMessage.Samples[0].Body);

    private readonly Dictionary<ThemeId, RadioButton> _options = [];

    public ThemeWindow(ThemeId theme, Appearance appearance, PopupSize size, WindowIcon icon)
    {
        Title = "T3 Nudge";
        Icon = icon;
        Width = 780;
        Height = 860;
        MinWidth = 420;
        MinHeight = 420;
        FontFamily = NotificationView.UiFont;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var themes = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var id in ThemeCatalog.All)
        {
            themes.Children.Add(ThemeOption(id, id == theme));
        }

        var sizes = Choices("Pop-up size", [PopupSize.Small, PopupSize.Medium, PopupSize.Large], size, value => value.ToString(), value => SizeChosen?.Invoke(value));
        var appearances = Choices("Colors", Enum.GetValues<Appearance>(), appearance, AppearanceName, value => AppearanceChosen?.Invoke(value));

        var test = new Button { Content = "Show a test pop-up", FontSize = 15 };
        test.Click += (_, _) => TestRequested?.Invoke();
        var controls = new WrapPanel { Margin = new Thickness(8, 0), ItemSpacing = 24, LineSpacing = 8, Children = { sizes, test, appearances } };

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 14,
                Children =
                {
                    new TextBlock { Text = "Choose a theme", FontSize = 24, FontWeight = FontWeight.SemiBold, Margin = new Thickness(8, 0) },
                    new TextBlock
                    {
                        Text = "T3 Nudge pops up when T3 Code is waiting for you. Click a theme to use it. You can close this window and T3 Nudge keeps running. Open T3 Nudge again any time to come back here.",
                        FontSize = 15,
                        Margin = new Thickness(8, 0),
                        TextWrapping = TextWrapping.Wrap,
                    },
                    controls,
                    themes,
                },
            },
        };
    }

    public event Action<ThemeId>? ThemeChosen;

    public event Action<Appearance>? AppearanceChosen;

    public event Action<PopupSize>? SizeChosen;

    public event Action? TestRequested;

    public static string AppearanceName(Appearance value) => value == Appearance.System ? "Match system" : value.ToString();

    /// <summary>Shows a choice made elsewhere, such as the tray menu.</summary>
    public void Select(ThemeId id) => _options[id].IsChecked = true;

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
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18 };
        row.Children.Add(new TextBlock { Text = label, FontSize = 15, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Width = 90 });
        foreach (var value in values)
        {
            var option = new RadioButton
            {
                Content = name(value),
                GroupName = label,
                FontSize = 15,
                IsChecked = EqualityComparer<T>.Default.Equals(value, selected),
            };
            OnChosen(option, () => chosen(value));
            row.Children.Add(option);
        }

        return row;
    }

    private RadioButton ThemeOption(ThemeId id, bool selected)
    {
        var theme = ThemeCatalog.Get(id);
        var preview = new NotificationView { IsHitTestVisible = false, Focusable = false };
        preview.Display(Sample, theme.Next());
        KeyboardNavigation.SetTabNavigation(preview, KeyboardNavigationMode.None);

        var option = new RadioButton
        {
            GroupName = "theme",
            IsChecked = selected,
            Width = 340,
            Margin = new Thickness(6),
            VerticalContentAlignment = VerticalAlignment.Top,
            Content = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock { Text = theme.Name, FontSize = 17, FontWeight = FontWeight.SemiBold },
                    new TextBlock { Text = theme.Description, FontSize = 13, MinHeight = 34, TextWrapping = TextWrapping.Wrap },
                    new Viewbox { Height = 180, Child = preview },
                },
            },
        };
        OnChosen(option, () => ThemeChosen?.Invoke(id));
        _options[id] = option;
        return option;
    }
}

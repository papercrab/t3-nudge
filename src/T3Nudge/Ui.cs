using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>
/// The shared look of the app's window. Colors, square corners and thin lines follow the Paper Crab
/// brand guide: brass on black, rosewood on paper, and never both.
/// </summary>
internal static class Ui
{
    public const string InkKey = "NudgeInk";
    public const string EdgeKey = "NudgeEdge";
    public const string AccentKey = "NudgeAccent";

    private const string OnAccentKey = "NudgeOnAccent";
    private const string CardKey = "NudgeCard";
    private const string QuietKey = "NudgeQuiet";

    /// <summary>Paper Crab's reading font, for headings.</summary>
    private static readonly FontFamily Serif = new("avares://T3Nudge/Assets/Fonts#Gelasio, fonts:Inter#Inter");

    /// <summary>For the name Paper Crab and nothing else.</summary>
    private static readonly FontFamily BrandName = new("avares://T3Nudge/Assets/Fonts#Cinzel, fonts:Inter#Inter");

    public static FluentTheme Theme() => new()
    {
        Palettes =
        {
            [ThemeVariant.Light] = new ColorPaletteResources { Accent = Color.Parse("#813639"), RegionColor = Color.Parse("#EFEBE0"), BaseHigh = Color.Parse("#111111") },
            [ThemeVariant.Dark] = new ColorPaletteResources { Accent = Color.Parse("#B08D57"), RegionColor = Color.Parse("#0A0A0A"), BaseHigh = Color.Parse("#EDE6D6") },
        },
    };

    public static ResourceDictionary Colors() => new()
    {
        ["ControlCornerRadius"] = default(CornerRadius),
        ["OverlayCornerRadius"] = default(CornerRadius),
        ThemeDictionaries =
        {
            [ThemeVariant.Light] = Set("#111111", "#F7F3EA", "#B9B2A0", "#4A4A4A", "#813639", "#E0D9C7", "#D2CAB5", "#EFEBE0", "#3A3A3A"),
            [ThemeVariant.Dark] = Set("#EDE6D6", "#1A1A1A", "#4A4A4A", "#A39F95", "#B08D57", "#2C2A27", "#3D3A35", "#111111", "#FFFAEE"),
        },
    };

    public static TextBlock Text(string text, double size = 15, FontWeight weight = FontWeight.Normal) =>
        new() { Text = text, FontSize = size, FontWeight = weight, TextWrapping = TextWrapping.Wrap };

    public static TextBlock Title(string text, double size)
    {
        var title = Text(text, size, FontWeight.Bold);
        title.FontFamily = Serif;
        return title;
    }

    /// <summary>The maker's credit, with the name in its own lettering.</summary>
    public static StackPanel MadeBy()
    {
        var name = Text("Paper Crab", 14, FontWeight.Bold);
        name.FontFamily = BrandName;
        name[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(AccentKey);
        return new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, Children = { Note("Made by"), name } };
    }

    public static TextBlock Note(string text, double size = 14)
    {
        var note = Text(text, size);
        note[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(QuietKey);
        return note;
    }

    public static Button Button(string text, Action clicked, bool main = false)
    {
        var button = new Button { Content = text, FontSize = 15, FontWeight = FontWeight.SemiBold, Padding = new Thickness(16, 8) };
        if (main)
        {
            button.Classes.Add("accent");
        }

        button.Click += (_, _) => clicked();
        return button;
    }

    public static Border Panel(Control child, double padding = 20)
    {
        var panel = new Border { Child = child, Padding = new Thickness(padding) };
        panel[!Border.BackgroundProperty] = new DynamicResourceExtension(CardKey);
        return panel;
    }

    /// <summary>Marks a card as picked, pointed at, or neither. Pointing never looks like picking.</summary>
    public static void Outline(Border card, bool picked, bool pointedAt) =>
        card[!Border.BorderBrushProperty] = new DynamicResourceExtension(picked ? AccentKey : pointedAt ? EdgeKey : CardKey);

    /// <summary>The one solid label in the window, for the theme the pop-ups use now.</summary>
    public static Border InUse()
    {
        var words = Text("In use now", 14, FontWeight.Bold);
        var check = new Avalonia.Controls.Shapes.Path { Data = Geometry.Parse("M1,5 L4.5,9 L11,1"), StrokeThickness = 2.2, VerticalAlignment = VerticalAlignment.Center };
        words[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(OnAccentKey);
        check[!Avalonia.Controls.Shapes.Shape.StrokeProperty] = new DynamicResourceExtension(OnAccentKey);
        var label = new Border
        {
            Padding = new Thickness(10, 4),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, Children = { check, words } },
        };
        label[!Border.BackgroundProperty] = new DynamicResourceExtension(AccentKey);
        return label;
    }

    /// <summary>A labeled box to type in.</summary>
    public static StackPanel Field(string label, TextBox box)
    {
        AutomationProperties.SetName(box, label);
        return new StackPanel { Spacing = 4, Children = { Text(label, 14, FontWeight.SemiBold), box } };
    }

    public static TextBox Line(int length, string hint) =>
        new() { MaxLength = length, Watermark = hint, FontSize = 15 };

    public static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 10, LineSpacing = 8 };
        row.Children.AddRange(children);
        return row;
    }

    /// <summary>A page with its way back always in view.</summary>
    public static DockPanel Page(string title, Action back, params Control[] children)
    {
        var top = new StackPanel { Margin = new Thickness(28, 16, 28, 12), Spacing = 10, MaxWidth = 860, Children = { Button("‹  Back to themes", back), Title(title, 32), new Hatching() } };
        DockPanel.SetDock(top, Dock.Top);
        var content = new StackPanel { Margin = new Thickness(28, 4, 28, 28), Spacing = 16, MaxWidth = 860 };
        content.Children.AddRange(children);
        return new DockPanel { Children = { top, new ScrollViewer { Content = content } } };
    }

    public static NotificationView Preview(Scene scene)
    {
        var preview = new NotificationView { IsHitTestVisible = false, Focusable = false };
        preview.Display(ThemeWindow.Sample, scene);
        Avalonia.Input.KeyboardNavigation.SetTabNavigation(preview, Avalonia.Input.KeyboardNavigationMode.None);
        return preview;
    }

    public static string Byline(string? credit, string? collection, int pictures = 1) =>
        string.Join("  ·  ", new[] { credit is null ? null : $"By {credit}", collection, pictures > 1 ? $"{pictures} pictures" : null }.Where(part => part is not null));

    public static FilePickerFileType ThemeFiles { get; } = new("T3 Nudge theme") { Patterns = ["*.json"], MimeTypes = ["application/json"] };

    private static ResourceDictionary Set(
        string ink, string card, string edge, string quiet, string accent, string button, string buttonHover, string onInk, string inkHover) => new()
    {
        [InkKey] = Brush.Parse(ink),
        [CardKey] = Brush.Parse(card),
        [EdgeKey] = Brush.Parse(edge),
        [QuietKey] = Brush.Parse(quiet),
        [AccentKey] = Brush.Parse(accent),
        [OnAccentKey] = Brush.Parse(onInk),

        // These names belong to the Fluent controls.
        ["ButtonBackground"] = Brush.Parse(button),
        ["ButtonBackgroundPointerOver"] = Brush.Parse(buttonHover),
        ["ButtonBackgroundPressed"] = Brush.Parse(buttonHover),
        ["AccentButtonBackground"] = Brush.Parse(ink),
        ["AccentButtonBackgroundPointerOver"] = Brush.Parse(inkHover),
        ["AccentButtonBackgroundPressed"] = Brush.Parse(inkHover),
        ["AccentButtonForeground"] = Brush.Parse(onInk),
        ["AccentButtonForegroundPointerOver"] = Brush.Parse(onInk),
        ["AccentButtonForegroundPressed"] = Brush.Parse(onInk),
        ["ExpanderHeaderBackground"] = Brush.Parse(card),
        ["ExpanderHeaderBackgroundPointerOver"] = Brush.Parse(button),
        ["ExpanderHeaderBackgroundPressed"] = Brush.Parse(button),
        ["ExpanderHeaderBorderBrush"] = Brush.Parse(edge),
        ["ExpanderContentBackground"] = Brush.Parse(card),
        ["ExpanderContentBorderBrush"] = Brush.Parse(edge),
    };
}

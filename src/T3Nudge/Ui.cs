using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>The shared look of the app's window.</summary>
internal static class Ui
{
    private const string Card = "NudgeCard";
    private const string Edge = "NudgeEdge";
    private const string Quiet = "NudgeQuiet";
    private const string Accent = "NudgeAccent";

    public static FluentTheme Theme() => new()
    {
        Palettes =
        {
            [ThemeVariant.Light] = new ColorPaletteResources { Accent = Color.Parse("#1b4ed8"), RegionColor = Color.Parse("#f5f6f9") },
            [ThemeVariant.Dark] = new ColorPaletteResources { Accent = Color.Parse("#346bf1"), RegionColor = Color.Parse("#131419") },
        },
    };

    public static ResourceDictionary Colors() => new()
    {
        ThemeDictionaries =
        {
            [ThemeVariant.Light] = Set("#ffffff", "#dfe2ea", "#5a6070", "#1b4ed8", "#e8ebf4", "#dadfed"),
            [ThemeVariant.Dark] = Set("#1d1f27", "#333746", "#a9afc0", "#7ea2ff", "#2d303d", "#3b3f50"),
        },
    };

    public static TextBlock Text(string text, double size = 15, FontWeight weight = FontWeight.Normal) =>
        new() { Text = text, FontSize = size, FontWeight = weight, TextWrapping = TextWrapping.Wrap };

    public static TextBlock Note(string text, double size = 14)
    {
        var note = Text(text, size);
        note[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(Quiet);
        return note;
    }

    public static Button Button(string text, Action clicked, bool main = false)
    {
        var button = new Button { Content = text, FontSize = 15, Padding = new Thickness(16, 8), CornerRadius = new CornerRadius(10) };
        if (main)
        {
            button.Classes.Add("accent");
        }

        button.Click += (_, _) => clicked();
        return button;
    }

    public static Border Panel(Control child, double padding = 20)
    {
        var panel = new Border { Child = child, Padding = new Thickness(padding), CornerRadius = new CornerRadius(18), BorderThickness = new Thickness(1) };
        panel[!Border.BackgroundProperty] = new DynamicResourceExtension(Card);
        panel[!Border.BorderBrushProperty] = new DynamicResourceExtension(Edge);
        return panel;
    }

    /// <summary>Marks a card as picked, pointed at, or neither.</summary>
    public static void Outline(Border card, bool strong) =>
        card[!Border.BorderBrushProperty] = new DynamicResourceExtension(strong ? Accent : Edge);

    /// <summary>A labeled box to type in.</summary>
    public static StackPanel Field(string label, TextBox box)
    {
        AutomationProperties.SetName(box, label);
        return new StackPanel { Spacing = 4, Children = { Text(label, 14, FontWeight.SemiBold), box } };
    }

    public static TextBox Line(int length, string hint) =>
        new() { MaxLength = length, Watermark = hint, FontSize = 15, CornerRadius = new CornerRadius(8) };

    public static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 10, LineSpacing = 8 };
        row.Children.AddRange(children);
        return row;
    }

    /// <summary>A page with its way back always in view.</summary>
    public static DockPanel Page(string title, Action back, params Control[] children)
    {
        var top = new StackPanel { Margin = new Thickness(28, 16, 28, 12), Spacing = 10, MaxWidth = 860, Children = { Button("‹  Back to themes", back), Text(title, 28, FontWeight.Bold) } };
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

    public static string Byline(string? credit, string? collection) =>
        string.Join("  ·  ", new[] { credit is null ? null : $"By {credit}", collection }.Where(part => part is not null));

    public static FilePickerFileType ThemeFiles { get; } = new("T3 Nudge theme") { Patterns = ["*.json"], MimeTypes = ["application/json"] };

    private static ResourceDictionary Set(string card, string edge, string quiet, string accent, string button, string buttonHover) => new()
    {
        [Card] = Brush.Parse(card),
        [Edge] = Brush.Parse(edge),
        [Quiet] = Brush.Parse(quiet),
        [Accent] = Brush.Parse(accent),

        // These names belong to the Fluent controls.
        ["ButtonBackground"] = Brush.Parse(button),
        ["ButtonBackgroundPointerOver"] = Brush.Parse(buttonHover),
        ["ButtonBackgroundPressed"] = Brush.Parse(buttonHover),
        ["ExpanderHeaderBackground"] = Brush.Parse(card),
        ["ExpanderHeaderBackgroundPointerOver"] = Brush.Parse(button),
        ["ExpanderHeaderBackgroundPressed"] = Brush.Parse(button),
        ["ExpanderHeaderBorderBrush"] = Brush.Parse(edge),
        ["ExpanderContentBackground"] = Brush.Parse(card),
        ["ExpanderContentBorderBrush"] = Brush.Parse(edge),
    };
}

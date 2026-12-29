using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Turns a description into a theme. Nothing is kept until the user saves it.</summary>
internal sealed class CreateThemeWindow : Window
{
    private readonly IReadOnlyList<ThemeMaker> _makers = ThemeMaker.FindAll();
    private readonly TextBox _wish = new()
    {
        AcceptsReturn = true,
        TextWrapping = TextWrapping.Wrap,
        FontSize = 15,
        Height = 84,
        MaxLength = 2000,
    };

    private readonly TextBlock _heading = Text("", 24, FontWeight.SemiBold);
    private readonly TextBlock _hint = Text("", 15);
    private readonly ComboBox _maker = new() { FontSize = 15 };
    private readonly Button _make = new() { FontSize = 15, Classes = { "accent" } };
    private readonly Button _cancel = new() { Content = "Cancel", FontSize = 15, IsVisible = false };
    private readonly ProgressBar _progress = new() { IsIndeterminate = true, IsVisible = false };
    private readonly TextBlock _status = Text("", 15);
    private readonly TextBox _paste = new() { AcceptsReturn = true, FontSize = 13, Height = 84, Watermark = "Paste the answer, or a theme someone shared with you" };
    private readonly WrapPanel _previews = new() { HorizontalAlignment = HorizontalAlignment.Center, IsVisible = false };
    private readonly TextBlock _name = Text("", 17, FontWeight.SemiBold);
    private readonly Button _save = new() { Content = "Save and use", FontSize = 15, Classes = { "accent" } };
    private readonly StackPanel _result;
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };
    private CancellationTokenSource? _work;
    private CustomTheme? _theme;
    private DateTime _started;

    /// <param name="existing">The theme to change, or null to make a new one.</param>
    public CreateThemeWindow(CustomTheme? existing, WindowIcon icon)
    {
        Title = "Make a theme";
        Icon = icon;
        Width = 780;
        Height = 860;
        MinWidth = 420;
        MinHeight = 420;
        FontFamily = NotificationView.UiFont;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        _maker.ItemsSource = _makers.Select(maker => maker.Name).ToList();
        _maker.SelectedIndex = _makers.Count > 0 ? 0 : -1;
        _maker.IsVisible = _makers.Count > 1;
        _make.IsVisible = _makers.Count > 0;
        _make.Click += async (_, _) => await MakeAsync();
        _cancel.Click += (_, _) => _work?.Cancel();
        _save.Click += (_, _) =>
        {
            if (_theme is { } theme)
            {
                Saved?.Invoke(theme);
            }
        };
        _clock.Tick += (_, _) => ShowElapsed();
        Closed += (_, _) =>
        {
            _clock.Stop();
            _work?.Cancel();
        };

        var privacy = _makers.Count == 0
            ? "Claude Code or Codex was not found on this computer. Use any other assistant with the steps below."
            : $"{string.Join(" or ", _makers.Select(maker => maker.Name))} draws it, using your own account and its usage limits. Only your description and the theme are sent.";
        var actions = new WrapPanel { ItemSpacing = 10, LineSpacing = 8, Children = { _make, _maker, _cancel } };

        var copy = new Button { Content = "1. Copy instructions", FontSize = 15 };
        copy.Click += async (_, _) => await CopyAsync();
        var show = new Button { Content = "3. Show the theme", FontSize = 15 };
        show.Click += (_, _) => ShowPasted();
        var otherWay = new Expander
        {
            Header = "Use another assistant, or paste a theme",
            IsExpanded = _makers.Count == 0,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Content = new StackPanel
            {
                Spacing = 10,
                Children = { copy, Text("2. Paste them into any AI chat, then paste its answer here:", 15), _paste, show },
            },
        };

        _result = new StackPanel { Spacing = 10, IsVisible = false, Children = { _name, _previews, _save } };
        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(28, 20),
                Spacing = 14,
                Children = { _heading, _hint, _wish, actions, Text(privacy, 13), _progress, _status, _result, otherWay },
            },
        };

        Use(existing);
        Opened += (_, _) => _wish.Focus();
    }

    /// <summary>Raised with the finished theme when the user keeps it.</summary>
    public event Action<CustomTheme>? Saved;

    public void ShowProblem(string text) => _status.Text = text;

    private static TextBlock Text(string text, double size, FontWeight weight = FontWeight.Normal) =>
        new() { Text = text, FontSize = size, FontWeight = weight, TextWrapping = TextWrapping.Wrap };

    // With a theme on screen, the box below changes it. Without one, it describes a new one.
    private void Use(CustomTheme? theme)
    {
        _theme = theme;
        _result.IsVisible = _previews.IsVisible = theme is not null;
        _heading.Text = theme is null ? "Make your own theme" : "Change your theme";
        _hint.Text = theme is null ? "Describe what you want around the message." : "Say what to change, or save it as it is.";
        _wish.Watermark = theme is null ? "For example: a sleepy orange cat with a ball of yarn" : "For example: make the ears bigger and use darker colors";
        _make.Content = theme is null ? "Make theme" : "Change it";
        _previews.Children.Clear();
        if (theme is null)
        {
            return;
        }

        _name.Text = $"{theme.Name}: {theme.Description}";
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            var preview = new NotificationView { IsHitTestVisible = false, Focusable = false };
            preview.Display(ThemeWindow.Sample, theme.Scene);
            _previews.Children.Add(new StackPanel
            {
                Margin = new Thickness(6),
                Children =
                {
                    Text(variant == ThemeVariant.Light ? "Light" : "Dark", 13),
                    new Viewbox { Width = 335, Child = new ThemeVariantScope { RequestedThemeVariant = variant, Child = preview } },
                },
            });
        }
    }

    private async Task MakeAsync()
    {
        var wish = _wish.Text?.Trim();
        if (_work is not null || _maker.SelectedIndex < 0)
        {
            return;
        }

        if (string.IsNullOrEmpty(wish))
        {
            _status.Text = "Type a description first.";
            _wish.Focus();
            return;
        }

        using var work = _work = new CancellationTokenSource();
        _started = DateTime.UtcNow;
        Busy(true);
        ShowElapsed();
        try
        {
            Use(await _makers[_maker.SelectedIndex].MakeAsync(wish, _theme, work.Token));
            _wish.Text = "";
            _status.Text = "Here it is. Save it, or say what to change above.";
        }
        catch (ThemeFormatException e)
        {
            _status.Text = $"{e.Message} Your description is still here, so you can try again.";
        }
        catch (OperationCanceledException)
        {
            _status.Text = "Stopped.";
        }
        finally
        {
            _work = null;
            Busy(false);
        }
    }

    private void Busy(bool busy)
    {
        _make.IsEnabled = _maker.IsEnabled = _save.IsEnabled = !busy;
        _cancel.IsVisible = _progress.IsVisible = busy;
        _clock.IsEnabled = busy;
    }

    private void ShowElapsed() =>
        _status.Text = $"Drawing. This can take a few minutes. {(int)(DateTime.UtcNow - _started).TotalSeconds} seconds so far.";

    private async Task CopyAsync()
    {
        var wish = _wish.Text?.Trim();
        if (string.IsNullOrEmpty(wish))
        {
            _status.Text = "Type a description first, then copy the instructions.";
            _wish.Focus();
            return;
        }

        if (Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(ThemeMaker.Instructions(wish, _theme));
            _status.Text = "Copied. Paste it into any AI chat.";
        }
    }

    private void ShowPasted()
    {
        if (_work is not null)
        {
            return;
        }

        try
        {
            Use(CustomTheme.Parse(_paste.Text ?? ""));
            _paste.Text = "";
            _status.Text = "Here it is. Save it, or say what to change above.";
        }
        catch (ThemeFormatException e)
        {
            _status.Text = $"{e.Message} Copy the whole answer and paste it again.";
        }
    }
}

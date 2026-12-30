using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Turns a description into a theme. Nothing is kept until the user saves it.</summary>
internal sealed class CreateThemePage : UserControl
{
    private const int UsualPictures = 3; // As many as most ready-made themes.

    private readonly IReadOnlyList<ThemeMaker> _makers = ThemeMaker.FindAll();
    private readonly TextBox _wish = new()
    {
        AcceptsReturn = true,
        TextWrapping = TextWrapping.Wrap,
        FontSize = 15,
        Height = 84,
        MaxLength = 2000,
    };

    private readonly NumericUpDown _count = new()
    {
        Minimum = 1,
        Maximum = CustomTheme.MostPictures,
        Increment = 1,
        FormatString = "0",
        ParsingNumberStyle = System.Globalization.NumberStyles.Integer,
        ClipValueToMinMax = true,
        FontSize = 16,
        Width = 130,
        HorizontalAlignment = HorizontalAlignment.Left,
    };

    private readonly TextBlock _hint = Ui.Text("", 16);
    private readonly ComboBox _maker = new() { FontSize = 15 };
    private readonly Button _make;
    private readonly Button _cancel;
    private readonly ProgressBar _progress = new() { IsIndeterminate = true, IsVisible = false };
    private readonly TextBlock _status = Ui.Text("", 15, FontWeight.Medium);
    private readonly TextBox _paste = new() { AcceptsReturn = true, FontSize = 14, Height = 84, Watermark = "Paste it here" };
    private readonly WrapPanel _previews = new() { ItemSpacing = 16, LineSpacing = 12 };
    private readonly TextBox _name = Ui.Line(CustomTheme.NameLength, "Give it a name");
    private readonly TextBox _about = Ui.Line(CustomTheme.DescriptionLength, "One short sentence");
    private readonly TextBox _credit = Ui.Line(CustomTheme.NameLength, "Your name or nickname (optional)");
    private readonly TextBox _collection = Ui.Line(CustomTheme.NameLength, "Group it with others (optional)");
    private readonly WrapPanel _saving;
    private readonly WrapPanel _leaving;
    private readonly StackPanel _result;
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };
    private CancellationTokenSource? _work;
    private CustomTheme? _theme;
    private bool _isSaved;
    private DateTime _started;
    private int _drawn;
    private int _asked;

    /// <param name="theme">The theme to start from, or null to describe one.</param>
    /// <param name="isSaved">Whether that theme is already one of the user's.</param>
    public CreateThemePage(CustomTheme? theme, bool isSaved)
    {
        _isSaved = isSaved;
        _maker.ItemsSource = _makers.Select(maker => maker.Name).ToList();
        _maker.SelectedIndex = _makers.Count > 0 ? 0 : -1;
        _maker.IsVisible = _makers.Count > 1;
        _make = Ui.Button("", async () => await MakeAsync(), main: true);
        _make.IsVisible = _makers.Count > 0;
        _cancel = Ui.Button("Stop", () => _work?.Cancel());
        _cancel.IsVisible = false;
        _clock.Tick += (_, _) => ShowElapsed();
        AutomationProperties.SetName(_wish, "Describe your theme");
        AutomationProperties.SetName(_maker, "Who draws it");
        AutomationProperties.SetName(_paste, "Theme to show");

        AutomationProperties.SetName(_count, "How many pictures should take turns?");
        var howMany = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                Ui.Text("How many pictures should take turns?", 16),
                _count,
                Ui.Note($"Type a number from 1 to {CustomTheme.MostPictures}. Each new pop-up shows a different picture. Three take about a minute. More take longer and use more of your AI plan.", 13.5),
            },
        };
        var privacy = _makers.Count == 0
            ? "To draw it here you need Claude Code or Codex. You can also use any AI chat, with the steps below."
            : $"{string.Join(" or ", _makers.Select(maker => maker.Name))} draws it with your own account, so it counts toward your usage there. Only your description and the drawing are sent.";
        var otherWay = new Expander
        {
            Header = Ui.Text("Use a different AI chat, or paste a theme from a friend"),
            IsExpanded = _makers.Count == 0,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Content = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    Ui.Text("From an AI chat: describe your theme above, copy the request, and paste it into the chat. Then bring its answer back here."),
                    Ui.Row(Ui.Button("Copy the request", async () => await CopyAsync())),
                    Ui.Text("From a friend: just paste the theme they sent."),
                    _paste,
                    Ui.Row(Ui.Button("Show the theme", ShowPasted)),
                },
            },
        };

        _saving = Ui.Row(Ui.Button("Save and use", () => Save(true), main: true), Ui.Button("Save for later", () => Save(false)));
        _leaving = Ui.Row(
            Ui.Text("Leave without saving?", 15, FontWeight.SemiBold),
            Ui.Button("Leave", () => BackRequested?.Invoke()),
            Ui.Button("Keep editing", () => _leaving!.IsVisible = false));
        _leaving.Children[0].VerticalAlignment = VerticalAlignment.Center;
        _leaving.IsVisible = false;
        _result = new StackPanel
        {
            Spacing = 16,
            Children =
            {
                _previews,
                Ui.Panel(new StackPanel
                {
                    Spacing = 14,
                    Children =
                    {
                        Ui.Field("Theme name", _name),
                        Ui.Field("Description", _about),
                        Ui.Field("Made by", _credit),
                        Ui.Field("Collection", _collection),
                        _saving,
                    },
                }),
            },
        };

        Content = Ui.Page(
            isSaved ? "Edit your theme" : theme is null ? "Make your own theme" : "Add this theme",
            GoBack,
            _leaving,
            _hint,
            _wish,
            howMany,
            Ui.Row(_make, _maker, _cancel),
            Ui.Note(privacy, 13.5),
            _progress,
            _status,
            _result,
            otherWay);

        _credit.Text = theme is null ? Settings.LoadCredit() : "";
        Show(theme);
        if (theme is not null)
        {
            (_credit.Text, _collection.Text) = (theme.Credit, theme.Collection);
        }
    }

    public event Action? BackRequested;

    // An emptied box means no change from what it started at.
    private int Count => (int)(_count.Value ?? _theme?.Pictures.Count ?? UsualPictures);

    /// <summary>Raised with the finished theme, and whether to use it now.</summary>
    public event Action<CustomTheme, bool>? Saved;

    public void ShowProblem(string text) => _status.Text = text;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _wish.Focus();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _clock.Stop();
        _work?.Cancel();
    }

    private bool HasChanges => _work is not null || (_theme is { } theme && (!_isSaved
        || (_name.Text ?? "") != theme.Name
        || (_about.Text ?? "") != theme.Description
        || (_credit.Text ?? "") != (theme.Credit ?? "")
        || (_collection.Text ?? "") != (theme.Collection ?? "")));

    /// <summary>Points out unsaved work. Closing a second time leaves anyway.</summary>
    public bool AsksBeforeClosing()
    {
        if (!HasChanges || _leaving.IsVisible)
        {
            return false;
        }

        GoBack();
        return true;
    }

    private void GoBack()
    {
        if (HasChanges)
        {
            _leaving.IsVisible = true;
            _leaving.BringIntoView();
            return;
        }

        BackRequested?.Invoke();
    }

    private void Save(bool use)
    {
        if (_theme is not { } theme)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_name.Text))
        {
            _status.Text = "Give your theme a name first.";
            _name.Focus();
            return;
        }

        var saved = theme.With(_name.Text, _about.Text, _credit.Text, _collection.Text);
        // Someone else's name on a shared theme is not this user's.
        if (saved.Credit is { } credit && credit != theme.Credit)
        {
            try
            {
                Settings.SaveCredit(credit);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // It only fills in the box next time.
            }
        }

        Saved?.Invoke(saved, use);
    }

    // With a theme on screen, the box below changes it. Without one, it describes a new one.
    private void Show(CustomTheme? theme)
    {
        _theme = theme;
        _result.IsVisible = theme is not null;
        _hint.Text = theme is null ? "What would you like to see around your messages?" : "Want something different? Say what to change.";
        _wish.Watermark = theme is null ? "For example: a sleepy orange cat with a ball of yarn" : "For example: make the ears bigger and use darker colors";
        _make.Content = theme is null ? "Draw my theme" : "Redraw it";
        _count.Value = theme?.Pictures.Count ?? UsualPictures;
        _previews.Children.Clear();
        if (theme is null)
        {
            return;
        }

        (_name.Text, _about.Text) = (theme.Name, theme.Description);
        var several = theme.Pictures.Count > 1;
        foreach (var (picture, number) in theme.Pictures.Select((picture, i) => (picture, i + 1)))
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            var mode = variant == ThemeVariant.Light ? "light mode" : "dark mode";
            _previews.Children.Add(new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    Ui.Note(several ? $"Picture {number}, {mode}" : $"In {mode}"),
                    new Viewbox { Width = 335, Child = new ThemeVariantScope { RequestedThemeVariant = variant, Child = Ui.Preview(picture) } },
                },
            });
        }
    }

    // A new drawing keeps the words the user already typed.
    private void ShowRedrawn(CustomTheme theme)
    {
        var (name, about, had) = (_name.Text, _about.Text, _theme is not null);
        Show(theme);
        if (had)
        {
            (_name.Text, _about.Text) = (name, about);
        }

        _isSaved = false;
    }

    private async Task MakeAsync()
    {
        var wish = _wish.Text?.Trim() is { Length: > 0 } text ? text : null;
        var count = Count;
        if (_work is not null || _maker.SelectedIndex < 0)
        {
            return;
        }

        if (wish is null && (_theme is null || _theme.Pictures.Count == count))
        {
            _status.Text = _theme is null ? "Describe your theme first." : "Say what to change, or choose another number of pictures.";
            _wish.Focus();
            return;
        }

        using var work = _work = new CancellationTokenSource();
        _started = DateTime.UtcNow;
        (_drawn, _asked) = (0, count);
        Busy(true);
        ShowElapsed();
        try
        {
            ShowRedrawn(await _makers[_maker.SelectedIndex].MakeAsync(wish, Unsigned(), count, drawn => _drawn = drawn, work.Token));
            _wish.Text = "";
            _status.Text = _theme!.Pictures.Count < count
                ? $"Here it is, but with {_theme.Pictures.Count} of the {count} pictures. Save it, or type {count} again and redraw it to add the rest."
                : "Here it is. Name it and save it, or say what to change.";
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

    // The assistant only needs the drawing, not who made it.
    private CustomTheme? Unsigned() => _theme?.With(_theme.Name, _theme.Description, null, null);

    private void Busy(bool busy)
    {
        _make.IsEnabled = _maker.IsEnabled = _saving.IsEnabled = _count.IsEnabled = !busy;
        _cancel.IsVisible = _progress.IsVisible = busy;
        _clock.IsEnabled = busy;
    }

    private void ShowElapsed() =>
        _status.Text = (_drawn == 0 ? "Drawing your theme. This can take a few minutes" : $"{_drawn} of {_asked} pictures are ready")
            + $" ({(int)(DateTime.UtcNow - _started).TotalSeconds} seconds so far).";

    private async Task CopyAsync()
    {
        var wish = _wish.Text?.Trim();
        if (string.IsNullOrEmpty(wish) && _theme is not null && _theme.Pictures.Count != Count)
        {
            wish = "Only change the number of pictures.";
        }

        if (string.IsNullOrEmpty(wish))
        {
            _status.Text = "Describe your theme first, then copy the request.";
            _wish.Focus();
            return;
        }

        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(ThemeMaker.Instructions(wish, Unsigned(), Count));
            _status.Text = Count > 5
                ? "Copied. Now paste it into your AI chat. A chat may cut off this many pictures. If it does, ask for fewer."
                : "Copied. Now paste it into your AI chat.";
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
            var theme = CustomTheme.Parse(_paste.Text ?? "");
            ShowRedrawn(theme);
            if (theme.Credit is not null)
            {
                (_name.Text, _about.Text, _credit.Text, _collection.Text) = (theme.Name, theme.Description, theme.Credit, theme.Collection);
            }

            _paste.Text = "";
            _status.Text = "Here it is. Name it and save it, or say what to change.";
        }
        catch (ThemeFormatException e)
        {
            _status.Text = $"{e.Message} Copy all of it and paste it again.";
        }
    }
}

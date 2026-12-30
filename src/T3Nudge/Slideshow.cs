using System.Text.Json;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>
/// Shows one large theme after another. It starts with themes on this computer. Other people's top
/// themes come from GitHub, and only after the user asks for them.
/// </summary>
internal sealed class Slideshow : UserControl
{
    private sealed record Slide(string Name, string Description, string Byline, Func<Scene> Scene, Action Use, Func<string, bool> Is, Uri? Page);

    private readonly TransitioningContentControl _stage = new() { PageTransition = new CrossFade(TimeSpan.FromMilliseconds(250)) };
    private readonly TextBlock _label = Ui.Note("", 14);
    private readonly Diamonds _place = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _status = Ui.Note("", 13.5);
    private readonly Button _community;
    private readonly Button _pause;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(6) };
    private IReadOnlyList<Slide> _slides = [];
    private CancellationTokenSource? _loading;
    private bool _hasCommunity;
    private bool _isPaused;
    private int _current;
    private string _theme;
    private Button _use = new();
    private Border _inUse = Ui.InUse();

    public Slideshow(string theme)
    {
        _theme = theme;
        var back = Ui.Button("‹", () => Turn(-1));
        var next = Ui.Button("›", () => Turn(1));
        AutomationProperties.SetName(back, "Previous theme");
        AutomationProperties.SetName(next, "Next theme");
        _pause = Ui.Button("Pause", () => Pause(!_isPaused));
        _community = Ui.Button("", ToggleCommunity);
        _status.VerticalAlignment = VerticalAlignment.Center;

        Content = Ui.Panel(new StackPanel
        {
            Spacing = 14,
            Children = { _label, _stage, Ui.Row(back, next, _pause, _place), Ui.Row(_community, _status) },
        });

        _timer.Tick += (_, _) =>
        {
            // Never turn the page while someone is reading or using it.
            if (!IsPointerOver && !IsKeyboardFocusWithin)
            {
                Turn(1);
            }
        };
        ShowFeatured();
        NameCommunityButton();
    }

    public event Action<string>? BuiltInChosen;

    public event Action<CustomTheme>? CommunityThemeChosen;

    public event Action<Uri>? LinkRequested;

    /// <summary>Marks the slide of the theme the pop-ups use, in place of its button.</summary>
    public void ShowCurrent(string theme)
    {
        _theme = theme;
        MarkSlide();
    }

    /// <summary>Lists this computer's themes, unless other people's are showing.</summary>
    public void ShowFeatured()
    {
        if (_hasCommunity)
        {
            return;
        }

        var ids = ThemeCatalog.CustomIds.Concat(ThemeCatalog.BuiltInIds.Where(id => id != ThemeCatalog.Default).Reverse());
        Show("Featured", ids.Select(id =>
        {
            var theme = ThemeCatalog.Get(id);
            var custom = ThemeCatalog.GetCustom(id);
            return new Slide(
                theme.Name, theme.Description, custom is null ? "By T3 Nudge" : Ui.Byline(custom.Credit, custom.Collection, custom.Pictures.Count),
                theme.Next, () => BuiltInChosen?.Invoke(id), current => current == id, null);
        }).ToList());
    }

    public void ShowCommunity(IReadOnlyList<CommunityTheme> themes)
    {
        _hasCommunity = themes.Count > 0;
        if (!_hasCommunity)
        {
            _status.Text = "Nobody has shared a theme yet. Yours could be the first.";
            ShowFeatured();
            return;
        }

        _status.Text = "";
        Show("Top themes from the community", themes.Select(top => new Slide(
            top.Theme.Name,
            top.Theme.Description,
            $"{Ui.Byline(top.Theme.Credit, top.Theme.Collection, top.Theme.Pictures.Count)}  ·  {(top.Votes == 1 ? "1 vote" : $"{top.Votes} votes")}",
            () => top.Theme.Scene,
            () => CommunityThemeChosen?.Invoke(top.Theme),
            current => ThemeCatalog.GetCustom(current)?.Json == top.Theme.Json,
            top.Page)).ToList());
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _timer.IsEnabled = !_isPaused;
        if (!_hasCommunity && Settings.Load<CommunityGallery>() == CommunityGallery.On)
        {
            _ = LoadAsync();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
        _loading?.Cancel();
    }

    private void Show(string label, IReadOnlyList<Slide> slides)
    {
        _label.Text = label;
        _slides = slides;
        _current = 0;
        Turn(0);
    }

    private void Turn(int by)
    {
        _current = (_current + by + _slides.Count) % _slides.Count;
        var slide = _slides[_current];
        _place.Show(_slides.Count, _current);
        AutomationProperties.SetName(_place, $"Theme {_current + 1} of {_slides.Count}");
        _use = Ui.Button("Use this theme", slide.Use, main: true);
        _inUse = Ui.InUse();
        _inUse.VerticalAlignment = VerticalAlignment.Center;
        MarkSlide();
        var actions = Ui.Row(_use, _inUse);
        if (slide.Page is { } page)
        {
            actions.Children.Add(Ui.Button("Vote on GitHub", () => LinkRequested?.Invoke(page)));
        }

        _stage.Content = new WrapPanel
        {
            ItemSpacing = 32,
            LineSpacing = 16,
            Children =
            {
                new Viewbox { Width = 420, Height = 302, Child = Ui.Preview(slide.Scene()) },
                new StackPanel
                {
                    Width = 340,
                    Spacing = 10,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { Ui.Title(slide.Name, 34), Ui.Text(slide.Description, 16), Ui.Note(slide.Byline), actions },
                },
            },
        };
        if (by != 0 && _timer.IsEnabled)
        {
            _timer.Stop(); // Gives the new slide its full time.
            _timer.Start();
        }
    }

    private void MarkSlide()
    {
        _inUse.IsVisible = _slides[_current].Is(_theme);
        _use.IsVisible = !_inUse.IsVisible;
    }

    private void Pause(bool pause)
    {
        _isPaused = pause;
        _pause.Content = pause ? "Play" : "Pause";
        _timer.IsEnabled = !pause;
    }

    private void ToggleCommunity()
    {
        var on = Settings.Load<CommunityGallery>() == CommunityGallery.Off;
        Settings.Save(on ? CommunityGallery.On : CommunityGallery.Off);
        if (on)
        {
            _ = LoadAsync();
        }
        else
        {
            _loading?.Cancel();
            _hasCommunity = false;
            ShowFeatured();
        }

        NameCommunityButton();
    }

    private void NameCommunityButton()
    {
        var on = Settings.Load<CommunityGallery>() == CommunityGallery.On;
        _community.Content = on ? "Hide community themes" : "Show top community themes";
        if (!on)
        {
            _status.Text = "Gets them from GitHub now and each time you open this window.";
        }
    }

    private async Task LoadAsync()
    {
        _loading?.Cancel();
        using var loading = _loading = new CancellationTokenSource();
        _status.Text = "Getting the top themes…";
        try
        {
            var themes = await CommunityThemes.LoadAsync(loading.Token);
            if (!loading.IsCancellationRequested)
            {
                ShowCommunity(themes);
            }
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or OperationCanceledException)
        {
            if (!loading.IsCancellationRequested)
            {
                _status.Text = "The community themes could not be loaded. Check your connection and open this window again.";
            }
        }
        finally
        {
            if (_loading == loading)
            {
                _loading = null;
            }
        }
    }
}

using Avalonia.Controls;
using Avalonia.Platform.Storage;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>The app's window. Shows one page at a time and keeps the user's themes.</summary>
internal sealed class ThemeWindow : Window
{
    private const int MaxFileSize = 1_000_000;

    /// <summary>What previews show: plain words, so the drawing is what stands out.</summary>
    public static readonly PendingRequest Sample = new(
        "sample", "", "Your project", "Needs your OK", "Can I test the new sign-in page?", true);

    private readonly HomePage _home;
    private string _theme;

    public ThemeWindow(string theme, Appearance appearance, PopupSize size, ApproveButton approve, WindowIcon icon)
    {
        Title = "T3 Nudge";
        Icon = icon;
        Width = 1000;
        Height = 860;
        MinWidth = 420;
        MinHeight = 420;
        FontFamily = NotificationView.UiFont;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        _theme = theme;
        _home = new HomePage(theme, appearance, size, approve);
        _home.ThemeChosen += id => ThemeChosen?.Invoke(id);
        _home.AppearanceChosen += value => AppearanceChosen?.Invoke(value);
        _home.SizeChosen += value => SizeChosen?.Invoke(value);
        _home.ApproveButtonChosen += value => ApproveButtonChosen?.Invoke(value);
        _home.TestRequested += () => TestRequested?.Invoke();
        _home.CornerRequested += () => CornerRequested?.Invoke();
        _home.MakeRequested += () => OpenCreate(null, null);
        _home.EditRequested += id => OpenCreate(id, ThemeCatalog.GetCustom(id));
        _home.AddFileRequested += async () => await AddFileAsync();
        _home.SaveFileRequested += async id => await SaveFileAsync(id);
        _home.CopyRequested += async id => await CopyAsync(id);
        _home.PostRequested += async id => await PostAsync(id);
        _home.DeleteRequested += Delete;
        _home.CollectionRequested += OpenCollection;
        _home.CommunityThemeChosen += UseCommunityTheme;
        _home.LinkRequested += async link => await Launcher.LaunchUriAsync(link);
        _home.FontChosen += UseFont;
        _home.AddFontRequested += async () => await AddFontAsync();
        _home.RemoveFontRequested += RemoveFont;
        Content = _home;
    }

    public event Action<string>? ThemeChosen;

    /// <summary>Raised after themes are added, changed or deleted, with the id of the one to use.</summary>
    public event Action<string>? ThemesChanged;

    public event Action<ApproveButton>? ApproveButtonChosen;

    public event Action<Appearance>? AppearanceChosen;

    public event Action<PopupSize>? SizeChosen;

    public event Action? TestRequested;

    /// <summary>Raised to return a dragged pop-up to its usual corner.</summary>
    public event Action? CornerRequested;

    /// <summary>Raised after <see cref="PopupFonts.Current"/> changes.</summary>
    public event Action? FontChanged;

    /// <summary>Shows a choice made elsewhere, such as the tray menu.</summary>
    public void Select(string id)
    {
        _theme = id;
        _home.Select(id);
    }

    /// <summary>Offers the way back to the corner only if the pop-up was moved.</summary>
    public void ShowPlace() => _home.ShowPlace();

    /// <summary>Draws the list again after a theme is added, changed or deleted.</summary>
    public void ListThemes(string selected)
    {
        _theme = selected;
        _home.ListThemes(selected);
    }

    // Closing the window would lose a drawing that is not saved. Quitting the app or the computer still works.
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        if (e.CloseReason == WindowCloseReason.WindowClosing && Content is CreateThemePage page && page.AsksBeforeClosing())
        {
            e.Cancel = true;
        }
    }

    private void OpenHome() => Content = _home;

    /// <param name="id">The saved theme to replace, or null to add a new one.</param>
    /// <param name="theme">The theme to start from, or null to describe one.</param>
    private void OpenCreate(string? id, CustomTheme? theme)
    {
        var page = new CreateThemePage(theme, isSaved: id is not null);
        page.BackRequested += OpenHome;
        page.Saved += (saved, use) =>
        {
            try
            {
                var savedId = ThemeCatalog.Save(saved, id);
                ThemesChanged?.Invoke(use ? savedId : _theme);
                OpenHome();
                _home.Say(use ? $"{saved.Name} is saved and in use." : $"{saved.Name} is saved in Your themes.");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                page.ShowProblem($"The theme could not be saved. {e.Message}");
            }
        };
        Content = page;
    }

    private void OpenCollection(IReadOnlyList<string> ids)
    {
        var page = new CollectionPage(ids.Select(ThemeCatalog.GetCustom).OfType<CustomTheme>().ToList());
        page.BackRequested += OpenHome;
        Content = page;
    }

    private void Delete(IReadOnlyList<string> ids)
    {
        var problem = "";
        foreach (var id in ids)
        {
            try
            {
                ThemeCatalog.Delete(id);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                problem = $"A theme could not be deleted. {e.Message}";
            }
        }

        ThemesChanged?.Invoke(ThemeCatalog.Has(_theme) ? _theme : ThemeCatalog.Default);
        _home.Say(problem.Length > 0 ? problem : ids.Count == 1 ? "Theme deleted." : $"{ids.Count} themes deleted.");
    }

    private void UseCommunityTheme(CustomTheme theme)
    {
        try
        {
            ThemesChanged?.Invoke(ThemeCatalog.Find(theme) ?? ThemeCatalog.Save(theme, null));
            _home.Say($"{theme.Name} is saved in Your themes and in use.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _home.Say($"The theme could not be saved. {e.Message}");
        }
    }

    private async Task AddFileAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new() { Title = "Choose a theme file", FileTypeFilter = [Ui.ThemeFiles] });
        if (files.Count == 0)
        {
            return;
        }

        try
        {
            await using var stream = await files[0].OpenReadAsync();
            if (stream.Length > MaxFileSize)
            {
                throw new ThemeFormatException("That file is too large to be a theme.");
            }

            using var reader = new StreamReader(stream);
            OpenCreate(null, CustomTheme.Parse(await reader.ReadToEndAsync()));
        }
        catch (Exception e) when (e is ThemeFormatException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            _home.Say(e.Message);
        }
    }

    private void UseFont(PopupFont font)
    {
        try
        {
            PopupFonts.Use(font);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _home.Say($"The font is in use, but the choice could not be saved. {e.Message}");
        }

        _home.ListFonts();
        FontChanged?.Invoke();
    }

    private void RemoveFont(PopupFont font)
    {
        try
        {
            PopupFonts.Remove(font);
            _home.Say($"{font.Name} is removed.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _home.Say($"{font.Name} could not be removed. {e.Message}");
        }

        _home.ListFonts();
        FontChanged?.Invoke();
    }

    private async Task AddFontAsync()
    {
        var picked = await StorageProvider.OpenFilePickerAsync(new()
        {
            Title = "Choose a font you are allowed to use",
            AllowMultiple = true,
            FileTypeFilter = [new("Fonts") { Patterns = ["*.ttf", "*.otf"], MimeTypes = ["font/ttf", "font/otf"] }],
        });
        if (picked.Count == 0)
        {
            return;
        }

        try
        {
            var files = new List<byte[]>();
            foreach (var file in picked)
            {
                await using var stream = await file.OpenReadAsync();
                if (stream.Length > PopupFonts.MaxFileSize)
                {
                    throw new FontFormatException($"{file.Name} is too large.");
                }

                using var copy = new MemoryStream();
                await stream.CopyToAsync(copy);
                files.Add(copy.ToArray());
            }

            var font = PopupFonts.Add(files);
            UseFont(font);
            _home.Say($"{font.Name} is added and in use.");
        }
        catch (Exception e) when (e is FontFormatException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            _home.Say(e is FontFormatException ? e.Message : $"The font could not be added. {e.Message}");
        }
    }

    private async Task SaveFileAsync(string id)
    {
        if (ThemeCatalog.GetCustom(id) is not { } theme)
        {
            return;
        }

        var file = await StorageProvider.SaveFilePickerAsync(new()
        {
            Title = "Save a copy to share",
            SuggestedFileName = string.Concat(theme.Name.Where(letter => char.IsLetterOrDigit(letter) || letter == ' ')),
            DefaultExtension = "json",
            FileTypeChoices = [Ui.ThemeFiles],
        });
        if (file is null)
        {
            return;
        }

        try
        {
            await using var stream = await file.OpenWriteAsync();
            stream.SetLength(0);
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync(theme.Json);
            _home.Say("Saved. Send that file to a friend, who can open it with Add a theme file.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            _home.Say($"The file could not be saved. {e.Message}");
        }
    }

    private async Task<bool> CopyAsync(string id)
    {
        if (ThemeCatalog.GetCustom(id) is not { } theme || Clipboard is not { } clipboard)
        {
            return false;
        }

        await clipboard.SetTextAsync(theme.Json);
        _home.Say($"{theme.Name} is copied. Paste it into a message to share it.");
        return true;
    }

    private async Task PostAsync(string id)
    {
        if (await CopyAsync(id) && ThemeCatalog.GetCustom(id) is { } theme)
        {
            if (theme.Json.Length > CommunityThemes.MostLetters)
            {
                var small = theme.Compact();
                if (small.Length > CommunityThemes.MostLetters)
                {
                    _home.Say($"{theme.Name} has too many pictures for a GitHub page. Save a file to send instead, or share a copy with fewer pictures.");
                    return;
                }

                await Clipboard!.SetTextAsync(small);
            }

            var opened = await Launcher.LaunchUriAsync(CommunityThemes.SharePage(theme.Name));
            _home.Say(opened
                ? $"{theme.Name} is copied. Paste it into the page that opened in your browser. It is public once you submit it."
                : "Your browser could not be opened.");
        }
    }
}

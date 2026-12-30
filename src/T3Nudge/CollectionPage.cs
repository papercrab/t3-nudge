using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using T3Nudge.Themes;

namespace T3Nudge;

/// <summary>Gets a set of themes ready to be minted as NFTs elsewhere.</summary>
internal sealed class CollectionPage : UserControl
{
    private readonly IReadOnlyList<(CustomTheme Theme, NotificationView Picture)> _items;
    private readonly TextBox _name = Ui.Line(CustomTheme.NameLength, "For example: Sleepy cats");
    private readonly TextBox _about = Ui.Line(400, "What ties these themes together?");
    private readonly TextBox _creator = Ui.Line(CustomTheme.NameLength, "Your name or artist name");
    private readonly CheckBox _mine = new() { Content = "I made these themes, or have permission to sell them", FontSize = 15 };
    private readonly TextBlock _status = Ui.Text("");

    public CollectionPage(IReadOnlyList<CustomTheme> themes)
    {
        _items = themes.Select(theme => (theme, Picture(theme))).ToList();
        _creator.Text = Settings.LoadCredit();
        var pictures = new WrapPanel { ItemSpacing = 16, LineSpacing = 16 };
        foreach (var (theme, picture) in _items)
        {
            pictures.Children.Add(Ui.Panel(
                new StackPanel
                {
                    Width = 224,
                    Spacing = 6,
                    Children = { new Viewbox { Height = 161, Child = picture }, Ui.Text(theme.Name, 15, Avalonia.Media.FontWeight.SemiBold), Ui.Note(Ui.Byline(theme.Credit, null), 13) },
                },
                12));
        }

        Content = Ui.Page(
            "Make an NFT collection",
            () => BackRequested?.Invoke(),
            Ui.Text("This saves a picture of each theme and its details in the format NFT marketplaces use. You choose where to mint them, with your own wallet. T3 Nudge never asks for a wallet, and nothing is minted or posted here. A theme with several pictures uses its first."),
            pictures,
            Ui.Panel(new StackPanel
            {
                Spacing = 14,
                Children = { Ui.Field("Collection name", _name), Ui.Field("About the collection", _about), Ui.Field("Creator", _creator), _mine },
            }),
            Ui.Row(Ui.Button("Save the collection…", async () => await SaveAsync(), main: true)),
            _status);
    }

    public event Action? BackRequested;

    // No T3 Code name or buttons: the picture is the artist's work, not a notification.
    private static NotificationView Picture(CustomTheme theme)
    {
        var picture = new NotificationView { IsHitTestVisible = false, Focusable = false };
        picture.DisplayPicture(theme.Name, theme.Credit is null ? "" : $"By {theme.Credit}", theme.Description, theme.Scene);
        return picture;
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim() ?? "";
        var creator = _creator.Text?.Trim() ?? "";
        if (name.Length == 0 || creator.Length == 0)
        {
            _status.Text = "Add a collection name and a creator first.";
            (name.Length == 0 ? _name : _creator).Focus();
            return;
        }

        if (_mine.IsChecked != true)
        {
            _status.Text = "Tick the box to say the themes are yours to use this way.";
            _mine.Focus();
            return;
        }

        if (TopLevel.GetTopLevel(this) is not { } window)
        {
            return;
        }

        var folders = await window.StorageProvider.OpenFolderPickerAsync(new() { Title = "Where should the collection go?" });
        if (folders.Count == 0 || folders[0].TryGetLocalPath() is not { } parent)
        {
            return;
        }

        try
        {
            var folder = Write(parent, name, _about.Text?.Trim() ?? "", creator);
            Settings.SaveCredit(creator);
            _status.Text = $"Saved in {folder}. Open READ ME FIRST for the next steps.";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _status.Text = $"The collection could not be saved. {e.Message}";
        }
    }

    /// <returns>The folder it made.</returns>
    public string Write(string parent, string name, string about, string creator) => NftCollection.Write(
        parent, name, about, creator,
        _items.Select(item => (item.Theme, (Action<string>)(path => SavePicture(item.Picture, path)))).ToList());

    private static void SavePicture(NotificationView picture, string path)
    {
        const int Sharpness = 2;
        var size = new PixelSize((int)picture.Width * Sharpness, (int)picture.Height * Sharpness);
        using var image = new RenderTargetBitmap(size, new Vector(96 * Sharpness, 96 * Sharpness));
        image.Render(picture);
        image.Save(path);
    }
}

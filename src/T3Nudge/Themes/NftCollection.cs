using System.Text.Encodings.Web;
using System.Text.Json;

namespace T3Nudge.Themes;

/// <summary>
/// Writes themes as pictures and ERC-721 metadata, the layout NFT marketplaces accept.
/// It never mints anything or touches a wallet.
/// </summary>
internal static class NftCollection
{
    private const string ImagePlaceholder = "ipfs://REPLACE_WITH_IMAGES_CID";

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <param name="parent">The folder to make the collection's folder in.</param>
    /// <param name="items">Each theme, and how to write its picture to a file.</param>
    /// <returns>The new folder. An existing one is never written over.</returns>
    public static string Write(string parent, string name, string description, string creator, IReadOnlyList<(CustomTheme Theme, Action<string> SavePicture)> items)
    {
        var folder = NewFolder(parent, name);
        var images = System.IO.Directory.CreateDirectory(Path.Combine(folder, "images")).FullName;
        var metadata = System.IO.Directory.CreateDirectory(Path.Combine(folder, "metadata")).FullName;
        var themes = System.IO.Directory.CreateDirectory(Path.Combine(folder, "themes")).FullName;
        for (var i = 0; i < items.Count; i++)
        {
            var (theme, savePicture) = items[i];
            var number = i + 1;
            savePicture(Path.Combine(images, $"{number}.png"));
            File.WriteAllText(Path.Combine(themes, $"{number}.json"), theme.Json);
            WriteJson(Path.Combine(metadata, $"{number}.json"), new
            {
                name = theme.Name,
                description = theme.Description,
                image = $"{ImagePlaceholder}/{number}.png",
                attributes = new[]
                {
                    new { trait_type = "Creator", value = theme.Credit ?? creator },
                    new { trait_type = "Collection", value = name },
                    new { trait_type = "Type", value = "T3 Nudge theme" },
                },
            });
        }

        WriteJson(Path.Combine(folder, "collection.json"), new { name, description, creator, image = $"{ImagePlaceholder}/1.png", size = items.Count });
        File.WriteAllText(Path.Combine(folder, "READ ME FIRST.txt"), $"""
            {name}

            These files are ready for an NFT marketplace or minting tool. Nothing has been minted.

            images     one picture for each theme
            metadata   the matching details, in the common ERC-721 format
            themes     the themes themselves, which work in T3 Nudge

            1. Upload the images folder to IPFS, or let your minting tool do it.
            2. If you uploaded it yourself, replace REPLACE_WITH_IMAGES_CID in the metadata files
               and collection.json with the address you got.
            3. Mint with the tool you chose. It asks for your wallet. T3 Nudge never does.

            Minting is public, can cost money and usually cannot be undone. Only mint work you own.
            """);
        return folder;
    }

    private static string NewFolder(string parent, string name)
    {
        var safe = string.Concat(name.Select(letter => char.IsLetterOrDigit(letter) || letter is ' ' or '-' ? letter : '-')).Trim(' ', '-');
        var start = Path.Combine(parent, safe.Length == 0 ? "Theme collection" : safe + " collection");
        var folder = start;
        for (var i = 2; System.IO.Directory.Exists(folder) || File.Exists(folder); i++)
        {
            folder = $"{start} {i}";
        }

        return System.IO.Directory.CreateDirectory(folder).FullName;
    }

    private static void WriteJson(string path, object value) => File.WriteAllText(path, JsonSerializer.Serialize(value, Options));
}

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using Avalonia.Platform;
using SkiaSharp;

namespace T3Nudge;

/// <param name="IsAdded">Whether the user added it, rather than it coming with the app.</param>
internal sealed record PopupFont(string Name, FontFamily Family, bool IsAdded);

/// <summary>The font could not be used. The message is written for the user.</summary>
internal sealed class FontFormatException(string message) : Exception(message);

/// <summary>
/// The fonts for pop-ups: ones that come with the app, and files the user added. The app's own window
/// keeps its font, so a font that cannot be read never hides the way to change it back.
/// </summary>
internal static class PopupFonts
{
    public const int MaxFileSize = 30_000_000;

    private const string AddedPrefix = "added:";

    // All under the SIL Open Font License. See Assets/Fonts/Licenses.
    private static readonly PopupFont[] BuiltIn =
    [
        new("Nunito", NotificationView.UiFont, false),
        .. new[] { "Roboto", "Open Sans", "Montserrat", "Poppins", "Fredoka", "Gelasio", "Atkinson Hyperlegible" }
            .Select(name => new PopupFont(name, new($"avares://T3Nudge/Assets/Fonts#{name}, fonts:Inter#Inter"), false)),
        new("Inter", new("fonts:Inter#Inter"), false),
    ];

    private static readonly AddedFonts Added = new();

    public static IReadOnlyList<PopupFont> All => [.. BuiltIn, .. Added.Names.Select(FromAdded)];

    public static PopupFont Current { get; private set; } = BuiltIn[0];

    /// <summary>Themes with their own lettering keep it until the user picks another font.</summary>
    public static bool IsDefault => Current == BuiltIn[0];

    private static string Folder => Path.Combine(Settings.Directory, "fonts");

    /// <summary>Call once, after the app's graphics have started.</summary>
    public static void Load()
    {
        FontManager.Current.AddFontCollection(Added);
        if (Directory.Exists(Folder))
        {
            foreach (var file in Directory.EnumerateFiles(Folder))
            {
                try
                {
                    Added.Add(FontFile.Read(File.ReadAllBytes(file)));
                }
                catch (Exception e) when (e is FontFormatException or IOException or UnauthorizedAccessException)
                {
                    Console.Error.WriteLine($"Skipped {file}: {e.Message}");
                }
            }
        }

        var saved = Settings.LoadFont();
        Current = All.FirstOrDefault(font => IdOf(font) == saved) ?? BuiltIn[0];
    }

    public static void Use(PopupFont font)
    {
        Current = font;
        Settings.SaveFont(IdOf(font));
    }

    /// <summary>Keeps a copy of the files. Several can be one font in different weights.</summary>
    /// <returns>The font from the first file.</returns>
    /// <exception cref="FontFormatException"/>
    public static PopupFont Add(IReadOnlyList<byte[]> files)
    {
        var fonts = files.Select(FontFile.Read).ToList(); // All are checked before any is kept.
        Directory.CreateDirectory(Folder);
        foreach (var font in fonts)
        {
            File.WriteAllBytes(PathFor(font), font.Data);
            Added.Add(font);
        }

        return FromAdded(fonts[0].Name);
    }

    public static void Remove(PopupFont font)
    {
        foreach (var file in Added.Files(font.Name))
        {
            File.Delete(PathFor(file));
        }

        Added.Remove(font.Name);
        if (Current == font)
        {
            Use(BuiltIn[0]);
        }
    }

    private static PopupFont FromAdded(string name) => new(name, new($"{AddedFonts.Address}#{name}, fonts:Inter#Inter"), true);

    private static string IdOf(PopupFont font) => font.IsAdded ? AddedPrefix + font.Name : font.Name;

    private static string PathFor(FontFile font) =>
        Path.Combine(Folder, $"font-{Regex.Replace(font.Name.ToLowerInvariant(), "[^a-z0-9]+", "-")}-{font.Weight}{(font.IsSlanted ? "-italic" : "")}.ttf");
}

/// <summary>One weight of a font, checked so that messages can be read in it.</summary>
internal sealed record FontFile(string Name, int Weight, bool IsSlanted, byte[] Data)
{
    /// <exception cref="FontFormatException"/>
    public static FontFile Read(byte[] data)
    {
        using var typeface = SKTypeface.FromStream(new MemoryStream(data))
            ?? throw new FontFormatException("That file is not a font T3 Nudge can use. Choose a .ttf or .otf file.");
        if (!typeface.ContainsGlyphs("ABCXYZabcxyz0123456789.,?/-"))
        {
            throw new FontFormatException($"{typeface.FamilyName} has no ordinary letters or numbers, so messages could not be read in it.");
        }

        // Some files put the weight in the name, which would list each one as its own font.
        var name = Regex.Replace(typeface.FamilyName, @"[#,\p{C}]| (Thin|Extra ?Light|Light|Medium|Semi ?Bold|Extra ?Bold)$", "", RegexOptions.IgnoreCase).Trim();
        return new(name.Length == 0 ? "My font" : name, typeface.FontWeight, typeface.IsItalic, data);
    }
}

/// <summary>Lets Avalonia use font files that did not come with the app.</summary>
internal sealed class AddedFonts : FontCollectionBase
{
    public const string Address = "fonts:Added";

    private const int BoldFrom = 600;

    private readonly List<FontFile> _files = [];
    private readonly Dictionary<(FontFile File, FontSimulations Simulations), IGlyphTypeface> _loaded = [];
    private IFontManagerImpl? _manager;

    public IEnumerable<string> Names => _files.Select(file => file.Name).Distinct().Order(StringComparer.CurrentCultureIgnoreCase);

    public override Uri Key { get; } = new(Address);

    public override int Count => Names.Count();

    public override FontFamily this[int index] => new($"{Address}#{Names.ElementAt(index)}");

    public override IEnumerator<FontFamily> GetEnumerator() => Names.Select(name => new FontFamily($"{Address}#{name}")).GetEnumerator();

    public override void Initialize(IFontManagerImpl fontManager) => _manager = fontManager;

    public IReadOnlyList<FontFile> Files(string name) => _files.Where(file => file.Name == name).ToList();

    public void Add(FontFile font)
    {
        _files.RemoveAll(file => file.Name == font.Name && file.Weight == font.Weight && file.IsSlanted == font.IsSlanted);
        _files.Add(font);
    }

    public void Remove(string name) => _files.RemoveAll(file => file.Name == name);

    public override bool TryGetGlyphTypeface(
        string familyName, FontStyle style, FontWeight weight, FontStretch stretch, [NotNullWhen(true)] out IGlyphTypeface? glyphTypeface)
    {
        glyphTypeface = null;
        var file = _files.Where(file => file.Name.Equals(familyName, StringComparison.OrdinalIgnoreCase))
            .OrderBy(file => file.IsSlanted)
            .ThenBy(file => Math.Abs(file.Weight - (int)weight))
            .FirstOrDefault();
        if (file is null || _manager is null)
        {
            return false;
        }

        // Many fonts come in one weight, so bold is drawn from it.
        var simulations = (int)weight >= BoldFrom && file.Weight < BoldFrom ? FontSimulations.Bold : FontSimulations.None;
        if (!_loaded.TryGetValue((file, simulations), out glyphTypeface)
            && _manager.TryCreateGlyphTypeface(new MemoryStream(file.Data), simulations, out glyphTypeface))
        {
            _loaded[(file, simulations)] = glyphTypeface;
        }

        return glyphTypeface is not null;
    }
}

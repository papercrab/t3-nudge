using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Media;

namespace T3Nudge.Themes;

/// <summary>What a user-made theme file holds: colors and shapes, never code.</summary>
internal sealed record CustomThemeFile(
    string? Name, string? Description, CustomColors? Light, CustomColors? Dark, double? Corner, CustomShape[]? Behind, CustomShape[]? Front,
    string? Credit = null, string? Collection = null, CustomPicture?[]? More = null, string? About = null);

/// <summary>Another picture that takes turns with the first. Colors it leaves out come from the first.</summary>
/// <param name="About">What it shows, in a few words, so that later pictures can differ from it.</param>
internal sealed record CustomPicture(
    CustomColors? Light, CustomColors? Dark, double? Corner, CustomShape[]? Behind, CustomShape[]? Front, string? About = null);

internal sealed record CustomColors(string? Box, string? Outline, string? Text, string? Muted, string? Button, string? ButtonText);

/// <summary>Either an SVG path or an ellipse given as center x, center y, radius x, radius y.</summary>
internal sealed record CustomShape(string? Path, double[]? Ellipse, string? Fill, string? Stroke, double? StrokeWidth);

/// <summary>The theme could not be used. The message is written for the user.</summary>
internal sealed class ThemeFormatException(string message) : Exception(message);

/// <summary>A theme made from a <see cref="CustomThemeFile"/>, checked so that the text stays readable.</summary>
/// <param name="Credit">Who made it, if they said.</param>
/// <param name="Collection">The set it belongs to, if any.</param>
/// <param name="Pictures">At least one. Each notification gets the next.</param>
internal sealed record CustomTheme(string Name, string Description, string? Credit, string? Collection, string Json, IReadOnlyList<Scene> Pictures)
{
    public const int NameLength = 40;
    public const int DescriptionLength = 120;
    public const int MostPictures = 20;

    private const int MaxLength = 1_000_000;
    private const int MaxShapes = 150;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        ReadCommentHandling = JsonCommentHandling.Skip,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };

    private static readonly Regex PathText = new(@"^[MmLlHhVvCcSsQqTtAaZz0-9eE\s,.+-]+$", RegexOptions.Compiled);
    private static readonly Regex HexColor = new("^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);

    /// <summary>The picture that stands for the whole theme.</summary>
    public Scene Scene => Pictures[0];

    public BoxTheme ToBoxTheme() => new(Name, Description, new Deck(Pictures, scene => scene));

    /// <summary>What each picture shows, where the assistant said so.</summary>
    public IReadOnlyList<string?> Abouts() => AllPictures(Read()).Select(picture => Short(picture.About, 100)).ToList();

    /// <summary>The same theme with only some of its pictures.</summary>
    public CustomTheme Part(int start, int count) =>
        start == 0 && count >= Pictures.Count ? this : Of(AllPictures(Read()).Skip(start).Take(count).ToArray());

    /// <summary>This theme with the other's pictures after its own.</summary>
    public CustomTheme Plus(CustomTheme other) => Of([.. AllPictures(Read()), .. AllPictures(other.Read())]);

    /// <summary>The file on one line, for places with a size limit.</summary>
    public string Compact() => JsonSerializer.Serialize(Read(), new JsonSerializerOptions(Options) { WriteIndented = false });

    /// <summary>The same drawing with other words on it. An empty name or description gets a stock one.</summary>
    public CustomTheme With(string? name, string? description, string? credit, string? collection)
    {
        return Parse(JsonSerializer.Serialize(Read() with { Name = name, Description = description, Credit = credit, Collection = collection }, Options));
    }

    /// <summary>Reads a theme, ignoring any words an assistant wrote around it.</summary>
    /// <exception cref="ThemeFormatException"/>
    public static CustomTheme Parse(string text)
    {
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        if (start < 0 || end < start)
        {
            throw new ThemeFormatException("No theme was found in the answer.");
        }

        if (end - start > MaxLength)
        {
            throw new ThemeFormatException("That theme is too large.");
        }

        CustomThemeFile? file;
        try
        {
            file = JsonSerializer.Deserialize<CustomThemeFile>(text[start..(end + 1)], Options);
        }
        catch (JsonException)
        {
            throw new ThemeFormatException("The theme is incomplete or has a mistake in it.");
        }

        if (file is not { Light: { } light, Dark: { } dark })
        {
            throw new ThemeFormatException("The theme has no colors.");
        }

        // A picture with nothing in it is left out rather than losing the whole theme.
        var more = (file.More ?? []).OfType<CustomPicture>()
            .Where(picture => (picture.Behind?.Length ?? 0) + (picture.Front?.Length ?? 0) > 0)
            .Take(MostPictures - 1)
            .ToArray();
        CustomPicture[] pictures = [new(light, dark, file.Corner, file.Behind, file.Front), .. more];
        if (pictures.Any(picture => (picture.Behind?.Length ?? 0) + (picture.Front?.Length ?? 0) > MaxShapes))
        {
            throw new ThemeFormatException("That theme has too many shapes.");
        }

        var name = Short(file.Name, NameLength) ?? "My theme";
        var description = Short(file.Description, DescriptionLength) ?? "A custom theme.";
        var credit = Short(file.Credit, NameLength);
        var collection = Short(file.Collection, NameLength);
        var scenes = pictures.Select(picture => (Scene)new CustomScene(
            Palette(picture.Light ?? light, false),
            Palette(picture.Dark ?? dark, true),
            (picture.Corner ?? file.Corner) is { } value && double.IsFinite(value) ? Math.Clamp(value, 0, 64) : 32,
            Shapes(picture.Behind ?? []),
            Shapes(picture.Front ?? []))).ToArray();
        var tidy = file with { Name = name, Description = description, Credit = credit, Collection = collection, More = more.Length > 0 ? more : null };
        return new(name, description, credit, collection, JsonSerializer.Serialize(tidy, Options), scenes);
    }

    private CustomThemeFile Read() => JsonSerializer.Deserialize<CustomThemeFile>(Json, Options)!;

    private CustomTheme Of(CustomPicture[] pictures)
    {
        var first = pictures[0];
        return Parse(JsonSerializer.Serialize(
            Read() with
            {
                Light = first.Light,
                Dark = first.Dark,
                Corner = first.Corner,
                Behind = first.Behind,
                Front = first.Front,
                About = first.About,
                More = pictures[1..],
            },
            Options));
    }

    // Each with its own colors, so it looks the same whichever picture comes first.
    private static CustomPicture[] AllPictures(CustomThemeFile file) =>
    [
        new(file.Light, file.Dark, file.Corner, file.Behind, file.Front, file.About),
        .. (file.More ?? []).OfType<CustomPicture>().Select(picture => picture with
        {
            Light = picture.Light ?? file.Light,
            Dark = picture.Dark ?? file.Dark,
            Corner = picture.Corner ?? file.Corner,
        }),
    ];

    private static string? Short(string? text, int length)
    {
        var line = Regex.Replace(text ?? "", @"[\s\p{C}]+", " ").Trim();
        return line.Length == 0 ? null : line.Length > length ? line[..length].TrimEnd() : line;
    }

    private static CustomDrawing[] Shapes(CustomShape?[] shapes) =>
        shapes.OfType<CustomShape>().Select(Drawing).OfType<CustomDrawing>().ToArray();

    // A shape with a mistake in it is left out rather than losing the whole theme.
    private static CustomDrawing? Drawing(CustomShape shape)
    {
        var fill = ColorOf(shape.Fill);
        var stroke = ColorOf(shape.Stroke);
        if (Outline(shape) is not { } outline || (fill is null && stroke is null))
        {
            return null;
        }

        var width = shape.StrokeWidth is { } value && double.IsFinite(value) ? Math.Clamp(value, 0.5, 40) : 2;
        return new(
            outline,
            fill is { } inside ? new SolidColorBrush(inside) : null,
            stroke is { } line ? new Pen(new SolidColorBrush(line), width, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round) : null);
    }

    private static Geometry? Outline(CustomShape shape)
    {
        if (shape.Ellipse is [var x, var y, var radiusX, var radiusY] && shape.Ellipse.All(value => Math.Abs(value) <= 2000))
        {
            return Themes.Shapes.Oval(x, y, Math.Abs(radiusX), Math.Abs(radiusY));
        }

        if (shape.Path is not { Length: > 0 and <= 8000 } path || !PathText.IsMatch(path))
        {
            return null;
        }

        try
        {
            var outline = Geometry.Parse(path);
            var bounds = outline.Bounds;
            return double.IsFinite(bounds.Width + bounds.Height) && bounds.Intersects(new Rect(Scene.Canvas)) ? outline : null;
        }
        catch (Exception)
        {
            return null; // Avalonia raises several unrelated types for a bad path.
        }
    }

    private static ThemePalette Palette(CustomColors colors, bool dark)
    {
        var stock = T3Theme.For(dark);
        var surface = ColorOf(colors.Box) ?? stock.Surface;
        var text = Readable(ColorOf(colors.Text) ?? stock.Text, surface, 4.5);
        var accent = ColorOf(colors.Button) ?? stock.Accent;
        var ghost = Themes.Shapes.Mix(surface, text, 0.07);
        return new(
            Surface: surface,
            Border: ColorOf(colors.Outline) ?? accent,
            Text: Readable(text, ghost, 4.5),
            Muted: Readable(ColorOf(colors.Muted) ?? text, surface, 4.5),
            Accent: accent,
            AccentHover: Themes.Shapes.Mix(accent, Themes.Shapes.InkColor, 0.12),
            AccentForeground: Readable(ColorOf(colors.ButtonText) ?? Colors.White, accent, 4.5),
            Ghost: ghost,
            GhostHover: Themes.Shapes.Mix(surface, text, 0.14));
    }

    private static Color? ColorOf(string? text) => text is not null && HexColor.IsMatch(text) ? Color.Parse(text) : null;

    /// <summary>Keeps a color that can be read on the background, or swaps it for black or white.</summary>
    private static Color Readable(Color color, Color background, double contrast) =>
        Contrast(color, background) >= contrast ? color
        : Contrast(Colors.White, background) >= Contrast(Colors.Black, background) ? Colors.White
        : Colors.Black;

    private static double Contrast(Color a, Color b)
    {
        var (one, two) = (Luminance(a), Luminance(b));
        return (Math.Max(one, two) + 0.05) / (Math.Min(one, two) + 0.05);
    }

    private static double Luminance(Color color)
    {
        static double Linear(byte part)
        {
            var value = part / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        return (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));
    }
}

internal sealed record CustomDrawing(Geometry Outline, IBrush? Fill, IPen? Stroke);

internal sealed record CustomScene(
    ThemePalette Light, ThemePalette Dark, double Corner, CustomDrawing[] Behind, CustomDrawing[] Front) : Scene
{
    // Artwork is cut out here, so it can never cover the message or the buttons.
    private static readonly Rect Message = new(114, 100, 392, 260);

    private static readonly Geometry AroundMessage = new CombinedGeometry(
        GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(Canvas)), new RectangleGeometry(Message));

    public override ThemePalette Palette(bool dark) => dark ? Dark : Light;

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        using (context.PushClip(new Rect(Canvas)))
        {
            DrawAll(context, Behind);
            context.DrawRectangle(
                new SolidColorBrush(palette.Surface), new Pen(new SolidColorBrush(palette.Border), 3), Body, Corner, Corner);
            using (context.PushGeometryClip(AroundMessage))
            {
                DrawAll(context, Front);
            }
        }
    }

    private static void DrawAll(DrawingContext context, CustomDrawing[] drawings)
    {
        foreach (var drawing in drawings)
        {
            context.DrawGeometry(drawing.Fill, drawing.Stroke, drawing.Outline);
        }
    }
}

using System.Globalization;
using Avalonia;
using Avalonia.Media;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

/// <summary>One swappable part of a robot.</summary>
/// <param name="Phrase">What it adds to the idea, such as "plant-watering".</param>
/// <param name="Label">Callout on the drawing.</param>
internal sealed record RobotPart(string Phrase, string Label, Geometry[] Shapes, string Details = "")
{
    /// <summary>Where the callout for a pair of arms ends.</summary>
    public Point ArmTip { get; init; } = new(44, 128);
}

/// <summary>Build ideas for robots, assembled from a head, a pair of arms and a base.</summary>
internal static class RobotTheme
{
    public static BoxTheme Create() => new(
        "Robot inventions",
        "A blueprint of a new robot idea each time, to spark a build.",
        new Deck(
            from head in Heads
            from arms in Arms
            from feet in Bases
            select new RobotScene(head, arms, feet),
            scene => ((RobotScene)scene).Arms));

    private static readonly RobotPart[] Heads =
    [
        new("Solar-powered", "Solar panel",
            [Line("M310 92 L310 66", 10), Shape("M222 66 L246 24 H398 L374 66 Z")],
            "M260 24 L236 66 M296 24 L274 66 M334 24 L312 66 M370 24 L348 66 M234 45 H386"),
        new("Sharp-eyed", "Camera eye",
            [new RectangleGeometry(new Rect(250, 26, 120, 64), 14, 14), Line("M330 26 L330 16", 6)],
            "M290 58 A20 20 0 1 0 330 58 A20 20 0 1 0 290 58 M301 58 A9 9 0 1 0 319 58 A9 9 0 1 0 301 58 M346 44 H356"),
        new("Sound-guided", "Listening dish",
            [Line("M310 92 L310 70", 10), Shape("M244 24 C250 84 370 84 376 24 Z")],
            "M310 60 L310 30 M302 30 A8 8 0 1 0 318 30 A8 8 0 1 0 302 30"),
        new("Weather-aware", "Wind sensor",
            [new RectangleGeometry(new Rect(262, 52, 96, 38), 10, 10), Line("M310 52 L310 24 M276 24 L344 24", 6), Oval(272, 24, 10), Oval(348, 24, 10)],
            "M280 70 H290 M304 70 H316 M330 70 H340"),
        new("Friendly", "Face screen",
            [new RectangleGeometry(new Rect(236, 22, 148, 68), 20, 20)],
            "M274 46 V54 M346 46 V54 M286 66 C298 78 322 78 334 66"),
    ];

    private static readonly RobotPart[] Arms =
    [
        new("plant-waterer", "Watering spout",
            [Line("M84 220 L48 220 L34 176", 12), Shape("M16 178 L40 162 L52 176 L28 192 Z"), Line("M536 220 L576 220 L590 260", 12), Shape("M570 256 H614 L608 304 H576 Z")],
            "M18 156 L12 146 M28 150 L24 138 M38 148 L38 136"),
        new("litter-picker", "Gripper claw",
            [Line("M84 220 L46 220 L46 176", 12), Line("M28 142 L30 172 L62 172 L64 142", 9), Line("M536 220 L586 220 L586 176", 12), Line("M568 142 L570 172 L602 172 L604 142", 9)]),
        new("wall-painter", "Paint roller",
            [Line("M84 220 L46 220 L46 170", 10), new RectangleGeometry(new Rect(20, 140, 50, 28), 8, 8), Line("M536 220 L586 220 L586 252", 10), Shape("M564 252 H610 V296 H564 Z")],
            "M564 268 C574 276 582 262 592 270 C600 276 606 268 610 268"),
        new("parts-sorter", "Magnet",
            [Line("M84 220 L46 220 L46 180", 12), Line("M28 134 L28 160 C28 184 64 184 64 160 L64 134", 13), Line("M536 220 L586 220 L586 180", 12), Line("M568 134 L568 160 C568 184 604 184 604 160 L604 134", 13)]),
        new("parcel-carrier", "Lift forks",
            [Line("M84 220 L56 220 L56 286 L18 286", 11), Line("M536 220 L570 220 L570 286 L618 286", 11), new RectangleGeometry(new Rect(578, 238, 38, 38), 3, 3)],
            "M578 252 H616 M597 238 V252") { ArmTip = new(54, 208) },
    ];

    private static readonly RobotPart[] Bases =
    [
        new("on tracks", "Tank tracks",
            [new RectangleGeometry(new Rect(150, 376, 320, 48), 24, 24)],
            "M168 400 A9 9 0 1 0 186 400 A9 9 0 1 0 168 400 M236 400 A9 9 0 1 0 254 400 A9 9 0 1 0 236 400 M304 400 A9 9 0 1 0 322 400 A9 9 0 1 0 304 400 M372 400 A9 9 0 1 0 390 400 A9 9 0 1 0 372 400 M436 400 A9 9 0 1 0 454 400 A9 9 0 1 0 436 400"),
        new("on big wheels", "Balance wheels",
            [Oval(190, 394, 32), Oval(430, 394, 32)],
            "M178 394 A12 12 0 1 0 202 394 A12 12 0 1 0 178 394 M418 394 A12 12 0 1 0 442 394 A12 12 0 1 0 418 394"),
        new("that hops", "Spring legs",
            [Line("M190 374 L214 382 L166 392 L214 402 L190 410", 6), Line("M430 374 L454 382 L406 392 L454 402 L430 410", 6), Line("M154 420 H226 M394 420 H466", 11)]),
        new("that hovers", "Lift fans",
            [Shape("M130 380 H270 L254 404 H146 Z"), Shape("M350 380 H490 L474 404 H366 Z")],
            "M160 414 V426 M186 414 V430 M214 414 V430 M240 414 V426 M380 414 V426 M406 414 V430 M434 414 V430 M460 414 V426"),
        new("that walks", "Walking legs",
            [Line("M180 374 L156 396 L176 422 L152 422", 10), Line("M280 374 L262 396 L282 422 L258 422", 10), Line("M340 374 L358 396 L338 422 L362 422", 10), Line("M440 374 L464 396 L444 422 L468 422", 10)]),
    ];
}

/// <summary>A blueprint is blue in both light and dark mode.</summary>
internal sealed record RobotScene(RobotPart Head, RobotPart Arms, RobotPart Base) : Scene
{
    private static readonly Color Paper = Color.Parse("#0f3a6d");
    private static readonly Color Chalk = Color.Parse("#bfe6ff");

    public override string Kicker => $"Build idea: {Head.Phrase} {Arms.Phrase} {Base.Phrase}";

    public override ThemePalette Palette(bool dark) => new(
        Surface: Color.Parse("#0b2d56"),
        Border: Color.Parse("#5f8fbd"),
        Text: Colors.White,
        Muted: Chalk,
        Accent: Color.Parse("#ffd166"),
        AccentHover: Color.Parse("#f2bf47"),
        AccentForeground: InkColor,
        Ghost: Paper,
        GhostHover: Color.Parse("#184a85"));

    public override void Draw(DrawingContext context, ThemePalette palette)
    {
        var sheet = new Rect(3, 3, Canvas.Width - 6, Canvas.Height - 6);
        context.DrawRectangle(new SolidColorBrush(Paper), new Pen(new SolidColorBrush(Chalk), 2), sheet, 14, 14);
        var grid = new Pen(new SolidColorBrush(Chalk, 0.12), 1);
        for (var x = 20.5; x < sheet.Right; x += 20)
        {
            context.DrawLine(grid, new Point(x, sheet.Top + 1), new Point(x, sheet.Bottom - 1));
        }

        for (var y = 20.5; y < sheet.Bottom; y += 20)
        {
            context.DrawLine(grid, new Point(sheet.Left + 1, y), new Point(sheet.Right - 1, y));
        }

        var chalk = new Pen(new SolidColorBrush(Chalk), 2.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
        var fill = new SolidColorBrush(palette.Surface);
        foreach (var part in new[] { Head, Arms, Base })
        {
            foreach (var shape in part.Shapes)
            {
                context.DrawGeometry(fill, chalk, shape);
            }

            if (part.Details.Length > 0)
            {
                context.DrawGeometry(null, new Pen(chalk.Brush, 2, lineCap: PenLineCap.Round), Shape(part.Details));
            }
        }

        context.DrawRectangle(fill, chalk, Body, 22, 22);

        Callout(context, Head.Label, new Point(440, 34), new Point(402, 46));
        Callout(context, Arms.Label, new Point(14, 66), Arms.ArmTip);
        Callout(context, Base.Label, new Point(510, 426), new Point(476, 412));
    }

    private static void Callout(DrawingContext context, string label, Point text, Point target)
    {
        var brush = new SolidColorBrush(Color.Parse("#ffd166"));
        var formatted = new FormattedText(
            label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(NotificationView.UiFont), 13, brush);
        var pen = new Pen(brush, 1.5, new DashStyle([3, 2], 0));
        var start = target.X < text.X
            ? new Point(text.X - 4, text.Y + (formatted.Height / 2))
            : new Point(text.X + 30, text.Y + formatted.Height + 2);
        context.DrawLine(pen, start, target);
        context.DrawText(formatted, text);
    }
}

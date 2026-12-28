using Avalonia;
using Avalonia.Media;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class FruitTheme
{
    private static readonly Color Green = Color.Parse("#4caf50");
    private static readonly Color DarkGreen = Color.Parse("#2e7d32");
    private static readonly Color Brown = Color.Parse("#8d5a34");
    private static readonly Color Cream = Color.Parse("#fff3c4");

    public static BoxTheme Create() => new(
        "Fruit",
        "Each message is a different fruit, with two smaller ones.",
        CharacterScene.Deck(Hosts, Friends));

    private static readonly Host[] Hosts =
    [
        new("Apple",
            [Oval(204, 130, 126, 76), Oval(416, 130, 126, 76), Oval(220, 345, 110, 66), Oval(400, 345, 110, 66)],
            [new(20, 20), new(556, 372)])
        {
            Tint = Color.Parse("#e5383b"),
            InFront =
            [
                new(Brown, Line("M310 80 C308 54 314 32 328 14", 11)),
                new(Green, Leaf(322, 46, 104, 34, 78)),
            ],
        },
        new("Pineapple",
            [Oval(310, 350, 200, 70)],
            [new(40, 20), new(536, 20)])
        {
            Tint = Color.Parse("#f2a900"),
            Behind =
            [
                new(DarkGreen, Leaf(300, 110, 130, 26, -62)),
                new(DarkGreen, Leaf(320, 110, 130, 26, 62)),
                new(Green, Leaf(304, 110, 122, 26, -34)),
                new(Green, Leaf(316, 110, 122, 26, 34)),
                new(Green, Leaf(310, 110, 106, 26, 0)),
            ],
        },
        new("Strawberry",
            [Shape("M88 320 C150 420 250 454 310 454 C370 454 470 420 532 320 Z")],
            [new(20, 20), new(556, 20)])
        {
            Tint = Color.Parse("#ff4d6d"),
            InFront =
            [
                new(Green, Leaf(310, 74, 150, 20, -84)),
                new(Green, Leaf(310, 74, 150, 20, 84)),
                new(Green, Leaf(310, 80, 104, 22, -52)),
                new(Green, Leaf(310, 80, 104, 22, 52)),
                new(DarkGreen, Line("M310 80 C308 60 312 40 322 26", 10)),
                new(Cream, Oval(230, 394, 5, 8)),
                new(Cream, Oval(284, 414, 5, 8)),
                new(Cream, Oval(338, 398, 5, 8)),
                new(Cream, Oval(392, 392, 5, 8)),
            ],
        },
        new("Watermelon",
            [Shape("M80 260 C80 490 540 490 540 260 Z")],
            [new(150, 18), new(400, 18)])
        {
            Tint = Color.Parse("#ef476f"),
            Behind = [new(DarkGreen, Line("M80 268 C82 492 538 492 540 268", 30))],
            InFront =
            [
                new(Brown, Oval(214, 386, 5, 8)),
                new(Brown, Oval(278, 400, 5, 8)),
                new(Brown, Oval(342, 400, 5, 8)),
                new(Brown, Oval(406, 386, 5, 8)),
            ],
        },
        new("Lemon",
            [
                Shape("M500 130 C560 150 580 200 622 214 C636 224 636 238 622 246 C580 260 560 310 500 330 Z"),
                Shape("M120 140 C70 160 54 200 18 216 C8 226 8 236 18 244 C54 260 70 300 120 320 Z"),
            ],
            [new(130, 384), new(420, 384)])
        {
            Tint = Color.Parse("#f4d000"),
            InFront = [new(Brown, Line("M320 90 L326 64", 9)), new(Green, Leaf(326, 66, 110, 32, 70)), new(DarkGreen, Leaf(324, 66, 90, 28, -66))],
        },
        new("Grapes",
            [
                Oval(140, 104, 46), Oval(225, 92, 46), Oval(310, 88, 46), Oval(395, 92, 46), Oval(480, 104, 46),
                Oval(84, 180, 44), Oval(80, 264, 44), Oval(536, 180, 44), Oval(540, 264, 44),
                Oval(120, 342, 46), Oval(500, 342, 46), Oval(205, 374, 46), Oval(290, 390, 46), Oval(375, 384, 46), Oval(444, 366, 42),
            ],
            [new(18, 18), new(540, 384)])
        {
            Tint = Color.Parse("#8e5bd6"),
            InFront = [new(Brown, Line("M310 44 L314 14", 10)), new(Green, Leaf(313, 38, 104, 32, 84))],
        },
    ];

    private static readonly Friend[] Friends =
    [
        new("Cherries",
        [
            new(DarkGreen, Line("M18 44 C20 24 32 12 42 6 C44 20 46 30 46 42", 3)),
            new(Color.Parse("#d90429"), Oval(18, 48, 12)),
            new(Color.Parse("#d90429"), Oval(46, 46, 12)),
        ]),
        new("Banana",
        [
            new(Color.Parse("#ffd93d"), Shape("M12 8 C8 36 26 58 58 54 C60 50 58 46 54 44 C36 44 24 30 22 8 Z")),
            new(Brown, Oval(17, 8, 5, 4)),
        ]),
        new("Orange",
        [
            new(Color.Parse("#ff8c1a"), Oval(32, 36, 24)),
            new(Green, Leaf(32, 14, 24, 8, 65)),
        ]),
        new("Blueberry",
        [
            new(Color.Parse("#4c6ef5"), Oval(32, 34, 24)),
            new(Color.Parse("#2b3fa0"), Shape("M32 18 L36 25 L44 25 L39 31 L42 39 L32 35 L22 39 L25 31 L20 25 L28 25 Z")),
        ]),
        new("Kiwi",
        [
            new(Brown, Oval(32, 32, 27, 24)),
            new(Color.Parse("#9bd22d"), Oval(32, 32, 22, 19)),
            new(Cream, Oval(32, 32, 7, 6)),
            new(InkColor, Union(Oval(18, 32, 2), Oval(46, 32, 2), Oval(32, 19, 2), Oval(32, 45, 2), Oval(22, 23, 2), Oval(42, 23, 2), Oval(22, 41, 2), Oval(42, 41, 2))),
        ]),
        new("Pear",
        [
            new(Brown, Line("M32 14 L35 4", 4)),
            new(Color.Parse("#c5d92d"), Union(Oval(32, 22, 11), Oval(32, 42, 19, 18), Shape("M22 18 L42 18 L48 34 L16 34 Z"))),
        ]),
    ];
}

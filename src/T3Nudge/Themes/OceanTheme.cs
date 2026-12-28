using Avalonia;
using Avalonia.Media;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class OceanTheme
{
    public static BoxTheme Create() => new(
        "Ocean animals",
        "A sea creature holds your message, with two small friends.",
        CharacterScene.Deck(Hosts, Friends));

    private static readonly Host[] Hosts =
    [
        new("Whale",
            [
                Shape("M440 370 C560 370 572 300 572 217 C558 206 534 182 534 145 C562 146 582 160 592 184 C601 158 616 144 636 143 C636 182 620 208 605 217 C630 330 580 402 440 370 Z"),
                Shape("M200 355 C196 400 222 432 276 442 C274 412 288 386 312 355 Z"),
                Line("M190 100 L190 66 C190 42 160 38 154 56 M190 66 C190 42 220 38 226 56", 9),
            ],
            [new(420, 26), new(400, 384)])
        {
            Eyes = [new(101, 235)],
        },
        new("Fish",
            [
                Shape("M500 230 C560 212 588 150 634 138 C614 200 614 260 634 322 C588 310 560 248 500 230 Z"),
                Shape("M190 100 C230 34 340 18 430 34 C408 56 410 78 422 100 Z"),
                Shape("M280 360 C288 408 330 436 392 438 C372 412 368 386 374 360 Z"),
            ],
            [new(462, 26), new(170, 384)])
        {
            Eyes = [new(101, 235)],
        },
        new("Octopus",
            [
                Oval(255, 88, 30),
                Oval(365, 88, 30),
                Line("M120 350 C116 400 84 392 66 424", 32),
                Line("M196 355 C196 410 166 404 158 436", 32),
                Line("M272 355 C274 404 252 412 256 438", 32),
                Line("M348 355 C346 404 368 412 364 438", 32),
                Line("M424 355 C424 410 454 404 462 436", 32),
                Line("M500 350 C504 400 536 392 554 424", 32),
            ],
            [new(130, 24), new(426, 24)])
        {
            Eyes = [new(255, 82), new(365, 82)],
        },
        new("Crab",
            [
                Line("M130 120 C90 110 66 96 58 76", 22),
                Line("M490 120 C530 110 554 96 562 76", 22),
                Shape("M34 84 C4 60 10 18 44 8 C38 26 44 38 56 44 C62 32 76 22 92 26 C102 56 80 92 34 84 Z"),
                Shape("M586 84 C616 60 610 18 576 8 C582 26 576 38 564 44 C558 32 544 22 528 26 C518 56 540 92 586 84 Z"),
                Line("M95 220 L44 206 L22 236 M95 270 L42 268 L22 304 M100 320 L50 330 L36 370", 18),
                Line("M525 220 L576 206 L598 236 M525 270 L578 268 L598 304 M520 320 L570 330 L584 370", 18),
                Line("M270 110 L266 62 M350 110 L354 62", 12),
                Oval(266, 54, 18),
                Oval(354, 54, 18),
            ],
            [new(170, 384), new(386, 384)])
        {
            Eyes = [new(266, 52), new(354, 52)],
        },
        new("Turtle",
            [
                Oval(60, 210, 54, 42),
                Shape("M150 350 C120 380 84 400 46 402 C50 440 130 452 230 355 Z"),
                Shape("M400 355 C440 420 500 440 540 420 C532 396 520 372 500 340 Z"),
                Shape("M150 110 C126 76 90 56 52 58 C50 90 76 120 110 140 Z"),
                Shape("M530 280 C570 282 596 296 612 318 C580 330 550 328 520 320 Z"),
            ],
            [new(190, 24), new(400, 24)])
        {
            Eyes = [new(38, 200)],
        },
        new("Jellyfish",
            [
                Oval(310, 126, 230, 110),
                new RectangleGeometry(new Rect(80, 126, 460, 160)),
                Line("M130 355 C110 384 150 404 126 440", 16),
                Line("M202 355 C182 384 222 408 198 446", 16),
                Line("M274 355 C254 384 294 408 270 446", 16),
                Line("M346 355 C366 384 326 408 350 446", 16),
                Line("M418 355 C438 384 398 408 422 446", 16),
                Line("M490 355 C510 384 470 404 494 440", 16),
            ],
            [new(18, 20), new(552, 20)])
        {
            Eyes = [new(280, 62), new(340, 62)],
        },
    ];

    private static readonly Friend[] Friends =
    [
        new("Little fish", [new(Color.Parse("#ff9f43"), Union(Shape("M3 32 C14 10 38 10 47 28 L61 14 C57 26 57 38 61 50 L47 36 C38 54 14 54 3 32 Z")))],
            new(16, 28)),
        new("Starfish", [new(Color.Parse("#ff7a6b"), Union(Line("M32 34 L32 10 M32 34 L55 27 M32 34 L46 54 M32 34 L18 54 M32 34 L9 27", 13), Oval(32, 34, 12)))],
            new(32, 30)),
        new("Seahorse", [new(Color.Parse("#f5c542"), Union(Line("M30 14 C46 18 42 30 38 36 C32 46 42 54 34 59 C27 62 23 55 28 52", 10), Oval(30, 14, 9), Line("M28 16 L13 20", 6), Shape("M42 26 L56 30 L42 42 Z")))],
            new(28, 12)),
        new("Baby jelly", [new(Color.Parse("#c08bff"), Union(Shape("M7 34 C7 0 57 0 57 34 Z"), Line("M16 34 C12 44 20 48 16 59 M32 34 C28 44 36 48 32 61 M48 34 C52 44 44 48 48 59", 6)))],
            new(24, 22)),
        new("Pufferfish", [new(Color.Parse("#2cc5b5"), Union(Oval(29, 32, 19), Line("M29 32 L29 6 M29 32 L29 58 M29 32 L10 13 M29 32 L10 51 M29 32 L48 13 M29 32 L48 51", 4), Shape("M44 32 L61 19 L61 45 Z")))],
            new(20, 27)),
        new("Baby octopus", [new(Color.Parse("#ff86b6"), Union(Oval(32, 23, 18), Line("M20 34 C20 46 10 46 7 55 M27 38 C27 50 22 52 23 60 M37 38 C37 50 42 52 41 60 M44 34 C44 46 54 46 57 55", 7)))],
            new(26, 22)),
    ];
}

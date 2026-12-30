using Avalonia.Media;
using static T3Nudge.Themes.ObjectScene;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class FemmeFataleTheme
{
    public static BoxTheme Create() => new(
        "Femme fatale",
        "A nightcap, a black cat full of city lights, and a love letter.",
        Deck(
            new("Nightcap", new(126, 134, 388, 252),
                "M74 84 C200 72 440 72 566 84 C584 88 582 130 576 190 C568 290 560 372 520 420 C490 450 420 454 320 454 C220 454 150 450 120 420 C80 372 72 290 64 190 C58 130 56 88 74 84 Z",
                On("#3a0410", "#fff3e6", "#ffcf9a", "#ffb55a", "#3a0a08", "#d0505c"))
            { Tones = ["#f0a8a0", "#c8182e", "#6a0618"], Frost = 0.6, Lettering = Print, Inside = DrinkInside, Front = DrinkFront },
            new("Black cat", new(122, 168, 396, 250),
                "M96 452 C30 440 20 340 50 240 C74 160 140 122 230 114 C330 104 440 108 520 150 C590 190 616 290 604 370 C598 430 570 452 520 454 C380 460 220 460 96 452 Z",
                On("#150a1c", "#fbf0f4", "#f0bfa0", "#d21f42", "#fff4f0", "#8a5a86"))
            { Tones = ["#2c1836", "#170b20"], Frost = 0.65, Back = CatTail, Inside = CatInside, Front = CatHead },
            new("Love letter", new(126, 42, 390, 250),
                "M88 22 C180 8 300 26 400 14 C470 6 530 12 552 20 C562 110 548 220 558 360 C400 372 240 372 82 360 C92 240 76 120 88 22 Z",
                On("#ffeeea", "#2c0a12", "#75303c", "#8d1026", "#fff4ee", "#ffffff"))
            { Tones = ["#f7b7ba", "#e88a94"], Frost = 0.58, Lettering = Print, Back = EnvelopeBack, Inside = LetterInside, Front = EnvelopeFront }));

    private static void DrinkInside(DrawingContext art)
    {
        // Ice, a slice of orange, and the color sinking to the bottom.
        art.Fill("#e0203a", "M40 132 C160 118 260 146 360 130 C460 116 540 138 600 128 V460 H40 Z");
        art.Fill("#8a0a20", "M40 330 C160 290 280 360 400 320 C490 294 560 330 600 316 V460 H40 Z");
        art.Fill("#ffb4a8", "M120 176 C160 146 224 150 246 184 C264 224 250 276 206 288 C158 296 116 272 108 236 C104 212 106 190 120 176 Z");
        art.Fill("#ff8a80", "M300 236 C346 208 406 224 418 266 C426 312 390 346 344 344 C300 340 272 306 278 272 C282 254 288 244 300 236 Z");
        art.Fill("#ff8a2c", Oval(486, 208, 74, 70));
        art.Fill("#ffc864", Oval(486, 208, 56, 53));
    }

    private static void DrinkFront(DrawingContext art)
    {
        // The rim, a curl of peel, and cherries sharing a stem.
        art.Fill("#50ffe0d4", "M74 84 C200 72 440 72 566 84 C574 92 480 104 320 104 C160 104 66 94 74 84 Z");
        art.Stroke("#c8620f", 19, $"M452 96 C426 58 446 18 490 14 C536 12 556 48 532 68 C510 84 484 66 494 46");
        art.Stroke("#ff9a34", 15, $"M451 92 C428 56 448 20 490 17 C532 15 550 48 529 65 C511 78 489 64 497 47");
        art.Stroke("#ffd9a0", 4, $"M446 74 C438 46 456 24 490 22 C516 22 532 36 531 50");
        art.Stroke("#5a7a3a", 3.5, $"M150 72 C156 40 176 18 208 8 C206 34 204 54 206 74");
        art.Fill("#7e0a20", Oval(150, 82, 21, 20));
        art.Fill("#7e0a20", Oval(207, 84, 20, 19));
        art.Fill("#d0203c", Oval(147, 79, 16, 15));
        art.Fill("#d0203c", Oval(204, 81, 15, 14));
        art.Stroke("#b0ffffff", 4, $"M138 75 C139 70 142 68 146 67 M195 77 C196 72 199 70 203 69");
        art.Stroke("#60ffffff", 6, $"M84 152 C84 220 92 280 104 330");
    }

    private static void CatTail(DrawingContext art) =>
        art.Fill(Draft.Down("#3a2246", "#170b20"), "M112 440 C40 420 -8 330 14 230 C24 182 58 160 60 120 C62 92 38 84 26 96 C10 90 16 58 44 58 C80 58 92 96 84 134 C76 172 52 200 48 240 C44 300 70 360 130 396 Z");

    private static void CatInside(DrawingContext art)
    {
        // The city at night, seen through her.
        art.Fill("#5a2a6a", "M20 300 C140 240 260 320 380 270 C480 230 560 280 620 250 V470 H20 Z");
        art.Fill("#a0204a", "M20 390 C160 340 300 410 420 370 C500 344 560 380 620 360 V470 H20 Z");
        art.Fill("#ffe2b0", Oval(170, 210, 44));
        string[] lights = ["#ff4a6a", "#ffb84a", "#ff7a3a", "#c06aff", "#ffd890"];
        for (var i = 0; i < 26; i++)
        {
            art.Fill(lights[i % 5], Oval(60 + (i * 97 % 520), 250 + (i * 61 % 180), 11 + (i * 7 % 13)));
        }
    }

    private static void CatHead(DrawingContext art)
    {
        art.Fill(Draft.Down("#3a2246", "#1d0f27"),
            "M396 108 C386 72 388 34 396 8 C416 16 434 28 446 42 C462 36 484 36 498 42 C510 28 528 14 548 7 C556 36 556 74 546 108 C536 142 506 156 471 156 C434 156 406 142 396 108 Z");
        art.Fill("#6a3a62", "M406 26 C416 32 426 40 432 50 C422 56 414 64 408 74 C404 58 404 42 406 26 Z");
        art.Fill("#6a3a62", "M538 25 C528 32 518 40 511 50 C522 56 530 64 536 74 C540 58 540 42 538 25 Z");
        art.Fill("#ffc75a", "M414 94 C424 80 444 82 456 98 C444 108 424 108 414 94 Z");
        art.Fill("#ffc75a", "M528 94 C518 80 498 82 486 98 C498 108 518 108 528 94 Z");
        art.Fill("#1a0c14", Oval(437, 95, 3.6, 9));
        art.Fill("#1a0c14", Oval(505, 95, 3.6, 9));
        art.Fill("#d21f42", "M464 113 C468 111 474 111 478 113 C477 119 474 121 471 122 C468 121 465 119 464 113 Z");
        art.Stroke("#8a5a86", 1.8, $"M471 122 C470 130 462 133 456 129 M471 122 C472 130 480 133 486 129");
        art.Stroke("#90f6dfe8", 1.5, $"M440 116 C420 112 400 112 378 118 M441 122 C424 124 408 130 392 138 M502 116 C522 112 542 112 564 118 M501 122 C518 124 534 130 550 138");
        art.Stroke("#8a1430", 9, $"M418 143 C446 164 498 164 526 143");
        art.Fill("#b8832e", Oval(472, 163, 10));
        art.Fill("#f2cd7c", Oval(470.5, 161.5, 8));
        art.Stroke("#40ffffff", 6, $"M66 292 C70 262 78 240 90 220");
    }

    private static void EnvelopeBack(DrawingContext art)
    {
        art.Fill("#40000000", "M36 196 C120 126 220 64 320 62 C420 64 520 126 604 196 C614 286 612 386 602 444 C420 464 220 464 38 444 C28 386 26 286 36 196 Z");
        art.Fill(Draft.Down("#b8203c", "#5e0a1c"), "M36 190 C120 120 220 58 320 56 C420 58 520 120 604 190 C612 280 610 380 600 436 C420 456 220 456 40 436 C30 380 28 280 36 190 Z");
    }

    private static void LetterInside(DrawingContext art)
    {
        art.Fill("#4f8a66", Leaf(150, 120, 120, 34, 130));
        art.Fill("#4f8a66", Leaf(452, 110, 120, 34, -140));
        art.Fill("#3f7a58", Leaf(300, 220, 130, 34, 70));
        art.Bloom(150, 100, 82, "#f0506c", "#b8143a", "#7e0a24", 7);
        art.Bloom(470, 96, 88, "#ff7f90", "#d02c50", "#8d1030", 7);
        art.Bloom(300, 226, 86, "#e83a5a", "#a80e30", "#6e0820", 7);
        art.Bloom(500, 260, 66, "#f0506c", "#b8143a", "#7e0a24", 7);
        art.Bloom(130, 290, 70, "#ff7f90", "#d02c50", "#8d1030", 7);
    }

    private static void EnvelopeFront(DrawingContext art)
    {
        art.Fill(Draft.Down("#e8a01c38", "#f0560a1c"), "M34 296 C130 330 230 380 320 384 C410 380 510 330 606 296 C614 350 612 400 600 438 C420 458 220 458 40 438 C28 400 26 350 34 296 Z");
        art.Fill(Draft.Down("#c0d23c58", "#407a1028"), "M42 438 C140 392 246 366 320 366 C394 366 500 392 598 438 C420 458 220 458 42 438 Z");

        // Wax, pressed by hand.
        art.Fill("#4d0812", "M286 380 C284 354 306 342 330 346 C356 344 368 364 362 386 C362 412 336 422 314 414 C294 412 280 400 286 380 Z");
        art.Fill("#a8142c", "M284 376 C282 350 304 338 328 342 C354 340 366 360 360 382 C360 408 334 418 312 410 C292 408 278 396 284 376 Z");
        art.Fill("#7e0c20", Oval(322, 376, 24));
        art.Fill("#96122a", Oval(323, 377.5, 22.5));
        art.Fill("#d8485a", "M322 392 C302 380 302 362 313 361 C318 361 321 364 322 368 C324 364 327 361 332 361 C343 363 342 380 322 392 Z");
        art.Stroke("#d8485a", 3, $"M291 370 C294 356 306 349 320 349");
    }
}

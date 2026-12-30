using Avalonia.Media;
using static T3Nudge.Themes.ObjectScene;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class ModernGirlTheme
{
    private const string Lid = "M132 20 C230 2 410 0 506 20 C574 36 592 110 588 180 C584 262 572 312 500 326 C410 340 230 340 140 326 C68 312 56 262 52 178 C50 104 62 36 132 20 Z";

    public static BoxTheme Create() => new(
        "Modern girl",
        "A soft handbag, a compact mirror and a perfume bottle, all in glass.",
        Deck(
            new("Handbag", new(126, 156, 388, 252),
                "M150 118 C230 104 410 104 492 118 C548 128 560 190 578 272 C596 356 604 420 548 440 C470 458 170 460 92 440 C36 424 46 352 64 270 C82 188 94 128 150 118 Z",
                On("#560a1c", "#fff5ee", "#ffd0c8", "#ffe9df", "#5a0a1c", "#9c4258"))
            { Tones = ["#e2506a", "#8c1430"], Frost = 0.62, Back = BagBack, Inside = BagInside, Front = BagFront },
            new("Compact mirror", new(122, 46, 396, 250), Lid,
                On("#f4f3fb", "#1c2430", "#465264", "#a52a55", "#ffffff", "#ffffff"))
            { Tones = ["#b9cbe8", "#e9b8c4", "#c98aa0"], Frost = 0.58, Back = CompactBack, Inside = CompactInside },
            new("Perfume", new(124, 160, 392, 250),
                "M250 104 C300 98 344 98 392 104 C440 110 480 114 524 134 C584 162 600 230 596 300 C592 390 566 446 482 450 C380 456 250 456 158 450 C74 446 48 388 44 298 C42 228 58 160 116 134 C160 114 206 110 250 104 Z",
                On("#fff2e4", "#2a1a10", "#664733", "#5a2c1a", "#fff4e6", "#ffffff"))
            { Tones = ["#ffe2bd", "#f6ae6c", "#dc7a48"], Frost = 0.52, Lettering = Print, Back = PerfumeBack, Inside = PerfumeInside, Front = PerfumeFront }));

    private static void BagBack(DrawingContext art) =>
        art.Stroke("#6a0f22", 13, $"M232 124 C222 44 280 24 326 26 C376 26 420 48 412 124");

    private static void BagInside(DrawingContext art)
    {
        // A silk scarf, sunglasses, a lipstick and a phone.
        art.Fill("#ff9a5c", "M30 300 C150 210 230 330 330 250 C420 180 500 260 620 200 V460 H30 Z");
        art.Fill("#ffd1a8", "M30 350 C160 270 240 380 340 310 C430 250 500 320 620 270 V320 C500 366 430 300 340 360 C240 424 160 320 30 396 Z");
        art.Fill("#e0327a", "M30 420 C180 350 260 440 380 390 C470 354 520 400 620 370 V460 H30 Z");
        art.Stroke("#4a6cf0", 84, $"M462 176 C458 210 452 250 446 286");
        art.Stroke("#a9c2ff", 56, $"M462 176 C458 210 452 250 446 286");
        art.Stroke("#ff2d5b", 28, $"M306 140 L304 160");
        art.Stroke("#e8bd62", 36, $"M302 186 L298 226");
        art.Fill("#2a1020", Oval(136, 200, 46, 38));
        art.Fill("#2a1020", Oval(230, 186, 42, 36));
    }

    private static void BagFront(DrawingContext art)
    {
        art.Stroke("#8a1a30", 14, $"M204 128 C190 26 262 6 322 8 C388 8 452 30 438 128");
        art.Stroke("#c8485e", 3, $"M200 104 C194 30 262 4 322 5 C376 5 428 20 438 74");
        foreach (var x in new[] { 204, 438 })
        {
            art.Fill("#7e5a22", Oval(x, 129, 13, 11));
            art.Fill("#e3bd70", Oval(x, 127, 12.5, 10));
            art.Fill("#8a1a30", Oval(x, 126, 6.5, 5));
        }

        // A tassel.
        art.Stroke("#e3bd70", 3, $"M438 130 C470 140 540 120 568 158 C578 172 580 184 580 196");
        art.Fill("#d98f84", "M572 200 C566 222 562 244 566 262 C574 268 592 268 600 260 C600 240 594 220 588 200 Z");
        art.Fill("#f0b3a6", "M572 200 C566 222 562 244 566 262 C572 264 576 264 580 262 C578 240 580 220 582 200 Z");
        art.Fill("#e3bd70", Oval(580, 197, 10, 8));
        art.Stroke("#66ffffff", 5, $"M84 268 C88 240 94 214 102 194");
    }

    private static void CompactBack(DrawingContext art)
    {
        // The powder half, lying flat.
        art.Fill("#9c7430", "M112 346 C220 358 420 358 528 346 C584 342 614 374 606 410 C594 455 470 459 320 459 C170 459 46 455 34 410 C26 374 56 342 112 346 Z");
        art.Fill("#dfb767", "M112 342 C220 354 420 354 528 342 C584 338 614 370 606 406 C594 450 470 454 320 454 C170 454 46 450 34 406 C26 370 56 338 112 342 Z");
        art.Fill("#7d2742", "M118 350 C220 361 420 361 522 350 C570 348 598 374 592 404 C580 440 460 445 320 445 C180 445 60 440 48 404 C42 374 70 348 118 350 Z");
        art.Fill("#c4677c", Oval(214, 402, 138, 33));
        art.Fill("#f0a3a8", Oval(212, 398, 134, 30));
        art.Fill("#f9c9c6", "M118 394 C160 374 232 380 284 392 C312 402 262 414 214 412 C166 412 98 408 118 394 Z");
        art.Fill("#d9b9a8", Oval(462, 403, 86, 32));
        art.Fill("#fbeadd", Oval(460, 396, 84, 29));
        art.Stroke("#e58a9c", 9, $"M392 400 C430 386 486 408 530 390");

        // Hinge and rim.
        art.Fill("#9c7430", Oval(320, 340, 62, 11));
        art.Stroke("#9c7430", 15, $"M320 338 C250 340 190 336 140 328 C68 314 56 264 52 180");
        art.Stroke("#dfb767", 12, $"{Lid}");
    }

    private static void CompactInside(DrawingContext art)
    {
        // The room behind you: a window, curtains, a lamp and flowers.
        art.Fill("#ffffff", "M330 40 C376 34 420 36 462 42 C468 96 466 150 460 196 C416 202 372 202 334 196 C326 150 326 92 330 40 Z");
        art.Fill("#9cc0f2", "M344 52 C380 48 416 50 448 54 C452 100 450 146 446 184 C410 188 376 188 346 184 C340 142 340 96 344 52 Z");
        art.Fill("#8a6fc0", "M476 0 H620 V350 H520 C540 230 500 130 476 0 Z");
        art.Fill("#ffd272", "M118 92 C146 82 176 82 206 92 C216 118 222 140 226 164 C184 176 140 176 98 164 C102 138 108 114 118 92 Z");
        art.Bloom(250, 268, 58, "#ff6f94", "#d82f60", "#ffd272");
        art.Bloom(342, 256, 50, "#ff9ab0", "#e84a78", "#ffd272");
        art.Bloom(420, 290, 46, "#ff6f94", "#d82f60", "#ffd272");
        art.Fill("#4f9070", Leaf(300, 330, 110, 28, -70));
        art.Fill("#3f7a5c", Leaf(320, 330, 120, 28, 74));
    }

    private static void PerfumeBack(DrawingContext art)
    {
        art.Fill("#a8772e", "M286 78 C304 72 338 72 356 78 C360 90 360 102 364 112 H278 C282 102 282 90 286 78 Z");
        art.Fill("#e3bd70", "M286 78 C304 72 326 72 338 74 C336 88 338 102 340 112 H278 C282 102 282 90 286 78 Z");
        art.Fill(Draft.Down("#ffd9b0", "#d9703f"), "M320 4 C352 2 372 20 372 44 C372 68 350 84 321 84 C292 84 270 68 270 44 C270 20 290 4 320 4 Z");
        art.Fill("#70ffffff", "M284 40 C284 24 298 14 314 13 C302 22 296 34 296 50 C290 50 284 48 284 40 Z");
    }

    private static void PerfumeInside(DrawingContext art)
    {
        art.Fill("#f08c4c", "M20 330 C180 270 300 366 420 306 C500 276 560 316 620 300 V470 H20 Z");
        art.Stroke("#8a5426", 9, $"M180 350 C230 340 280 310 340 246 C366 222 396 210 420 208");
        art.Fill("#6f9a3e", Leaf(236, 326, 96, 28, 118));
        art.Fill("#8db44a", Leaf(350, 240, 88, 26, -34));
        art.Bloom(168, 336, 62, "#fff6f0", "#ffb9b0", "#e2503c", 5);
        art.Bloom(300, 262, 66, "#fff6f0", "#ffb9b0", "#e2503c", 5);
        art.Bloom(424, 210, 58, "#fff6f0", "#ffb9b0", "#e2503c", 5);
        art.Bloom(500, 356, 64, "#fff6f0", "#ffb9b0", "#e2503c", 5);
    }

    private static void PerfumeFront(DrawingContext art)
    {
        // A ribbon tied at the neck.
        art.Fill("#9c2f4a", "M318 104 C290 74 240 72 228 92 C222 114 280 122 318 108 Z");
        art.Fill("#9c2f4a", "M324 104 C352 72 402 74 412 94 C416 116 362 122 324 108 Z");
        art.Fill("#c9546e", "M312 102 C290 82 254 80 244 92 C262 92 290 96 312 102 Z");
        art.Fill("#c9546e", "M330 102 C352 80 386 82 396 94 C376 92 352 96 330 102 Z");
        art.Fill("#9c2f4a", "M316 106 C300 120 288 132 268 138 C282 142 290 148 292 152 C308 140 318 124 322 108 Z");
        art.Fill("#9c2f4a", "M324 106 C336 124 350 134 372 138 C358 144 352 148 350 154 C334 142 322 124 320 108 Z");
        art.Fill("#b8405c", Oval(321, 105, 12, 10));
        art.Stroke("#90ffffff", 6, $"M66 282 C68 252 74 226 86 206");
    }
}

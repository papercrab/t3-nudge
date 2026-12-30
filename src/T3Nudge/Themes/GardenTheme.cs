using Avalonia.Media;
using static T3Nudge.Themes.ObjectScene;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class GardenTheme
{
    private const string PondEdge = "M84 120 C150 66 250 90 330 74 C430 54 560 70 598 150 C626 230 594 300 604 360 C608 430 520 446 430 438 C340 430 260 452 170 444 C70 438 22 380 38 290 C46 220 30 170 84 120 Z";

    public static BoxTheme Create() => new(
        "Garden",
        "Flowers under a bell jar, a planted glass bowl, and a lily pond.",
        Deck(
            new("Bell jar", new(130, 150, 380, 252),
                "M70 426 C60 300 58 196 120 122 C168 62 240 40 320 40 C402 40 474 62 521 122 C582 196 580 300 570 426 C400 438 240 438 70 426 Z",
                On("#f4faee", "#10261b", "#38563f", "#1d4a36", "#f3faee", "#ffffff"))
            { Tones = ["#d8ecf0", "#a8d098", "#5f9a5c"], Frost = 0.56, Back = JarBack, Inside = JarInside, Front = JarFront },
            new("Glass bowl", new(120, 160, 400, 248),
                "M120 130 C200 120 440 120 520 130 C590 160 616 240 606 310 C594 400 530 450 440 453 C360 457 280 457 200 453 C110 450 46 400 34 310 C24 240 50 160 120 130 Z",
                On("#0d2a22", "#f3fbec", "#bfe0b8", "#d3ef9c", "#12301f", "#437a5f"))
            { Tones = ["#8fd0a0", "#3f8a5c"], Frost = 0.62, Back = BowlPlants, Inside = BowlInside, Front = BowlFront },
            new("Lily pond", new(118, 134, 404, 252), PondEdge,
                On("#06303c", "#f0fbfa", "#b5e2dc", "#ffc2d2", "#4a1428", "#337a86"))
            { Tones = ["#4fc0c0", "#14708a"], Frost = 0.7, Back = PondBank, Inside = PondInside, Front = PondLilies }));

    private static void JarBack(DrawingContext art)
    {
        art.Fill("#30000000", Oval(320, 446, 296, 14));
        art.Fill("#6b4228", "M42 426 C200 412 440 412 598 426 C612 436 608 452 588 455 C420 462 220 462 52 455 C32 452 28 436 42 426 Z");
        art.Fill("#a06a42", "M42 426 C200 412 440 412 598 426 C606 432 604 440 592 442 C420 450 220 450 48 442 C36 440 34 432 42 426 Z");
        art.Fill("#a9cfc0", "M306 44 C308 34 306 30 302 24 C296 8 308 2 320 2 C333 2 345 8 338 24 C334 30 332 34 334 44 Z");
        art.Fill("#e6f5ee", Oval(315, 12, 5, 6));
    }

    private static void JarInside(DrawingContext art)
    {
        for (var i = 0; i < 24; i++)
        {
            art.Fill(i % 3 == 0 ? "#2f7a4c" : i % 3 == 1 ? "#5fa85a" : "#a0cf6a", Leaf(70 + (i * 22), 440, 170 + (i * 67 % 170), 26, (i * 41 % 50) - 25));
        }

        art.Bloom(160, 230, 56, "#ff8296", "#e23f66", "#ffd34a");
        art.Bloom(274, 130, 60, "#ffe07a", "#f5a83a", "#d8622c");
        art.Bloom(400, 200, 62, "#ffa872", "#f06a34", "#ffd34a");
        art.Bloom(500, 306, 54, "#f58ac0", "#cf3f8a", "#ffd34a");
        art.Bloom(330, 336, 56, "#ffffff", "#d8e4f4", "#ffc23a");
        art.Bloom(170, 360, 50, "#c9a0f0", "#8a56c8", "#ffd34a");
    }

    private static void JarFront(DrawingContext art)
    {
        art.Stroke("#90ffffff", 7, $"M96 258 C98 196 124 140 172 102");
        art.Stroke("#70ffffff", 6, $"M190 90 C196 86 202 82 208 80");

        // Ivy finding its way up the outside.
        art.Stroke("#2f5a3a", 3.5, $"M628 452 C590 440 612 380 588 340 C570 306 596 270 580 226");
        foreach (var (x, y, turn) in new[] { (600, 420, -60), (606, 388, 70), (594, 352, -70), (582, 318, 60), (588, 286, -64), (587, 258, 66), (580, 228, -10) })
        {
            art.Fill("#2f6b42", Leaf(x, y, 36, 15, turn));
            art.Fill("#6fa856", Leaf(x, y, 31, 8, turn - 5));
        }

        art.Bloom(48, 428, 24, "#ffffff", "#dfe8f0", "#f5b83a");
        art.Bloom(84, 440, 18, "#ff9fb4", "#e8597c", "#ffd34a");
    }

    private static void BowlPlants(DrawingContext art)
    {
        // Three habits of growth: grass, a broad-leaved herb and lavender.
        for (var i = 0; i < 26; i++)
        {
            art.Fill(i % 3 == 0 ? "#a9c066" : i % 3 == 1 ? "#5e8f4c" : "#3f6f42", Leaf(136 + (i * 4.6), 140, 76 + (i * 37 % 56), 4.4, (i * 29 % 60) - 40));
        }

        for (var stem = 0; stem < 6; stem++)
        {
            var (x, height, lean) = (288 + (stem * 18), 92 + (stem * 31 % 36), (stem - 2.5) * 9);
            art.Stroke("#3f5b36", 3, $"M{x} 142 C{x} {120 - (height * 0.3)} {x + lean} {140 - (height * 0.6)} {x + lean} {140 - height}");
            for (var pair = 1; pair <= 5; pair++)
            {
                var t = pair / 5.0;
                art.Fill("#2f6b42", Leaf(x + (lean * t), 140 - (height * t), 36 - (pair * 3), 13, -58 + (stem * 5)));
                art.Fill("#6fae5a", Leaf(x + (lean * t), 140 - (height * t), 36 - (pair * 3), 12, 52 + (stem * 5)));
            }
        }

        for (var stem = 0; stem < 9; stem++)
        {
            var (x, top, lean) = (420 + (stem * 10), 20 + (stem * 17 % 34), (stem - 3) * 8);
            art.Stroke("#6c8f5a", 2.2, $"M{x} 142 C{x} 100 {x + lean} 80 {x + lean} {top + 16}");
            for (var bud = 0; bud < 7; bud++)
            {
                art.Fill(bud % 2 == 0 ? "#7d62b0" : "#b39ade", Leaf(x + lean, top + 6 + (bud * 7), 12, 5, bud % 2 == 0 ? -42 : 42));
            }
        }
    }

    private static void BowlInside(DrawingContext art)
    {
        art.Fill("#7a4428", "M20 226 C140 190 220 250 320 220 C420 192 500 246 620 210 V470 H20 Z");
        art.Fill("#f0b060", "M20 326 C160 296 240 350 340 316 C430 290 510 338 620 308 V470 H20 Z");
        art.Fill("#8fc8d0", "M20 392 C160 366 260 402 360 380 C450 362 520 392 620 374 V470 H20 Z");
        art.Stroke("#f5e2b8", 8, $"M180 150 C170 230 220 260 196 330 M186 230 C220 260 250 270 260 320 M340 150 C350 230 310 270 340 340 M344 236 C380 262 390 290 382 330 M470 150 C460 240 510 260 486 332");
        for (var i = 0; i < 14; i++)
        {
            art.Fill(i % 2 == 0 ? "#b5ea78" : "#2f8a50", Leaf(60 + (i * 40), 228, 80 + (i * 13 % 30), 24, (i * 47 % 80) - 40));
        }
    }

    private static void BowlFront(DrawingContext art)
    {
        art.Fill("#70e4f6ea", "M116 130 C180 116 460 116 524 130 C520 144 440 148 320 148 C200 148 120 144 116 130 Z");
        art.Fill("#a0ffffff", "M116 130 C180 116 460 116 524 130 C460 124 180 124 116 130 Z");
        art.Stroke("#70ffffff", 7, $"M54 286 C55 256 62 232 76 210");

        // A trailing stem that has escaped.
        art.Stroke("#3f6f42", 3.5, $"M486 134 C540 112 574 140 590 176 C604 208 622 214 624 250");
        foreach (var (x, y, turn) in new[] { (530, 124, 10), (560, 138, 150), (582, 162, 40), (596, 192, 200), (612, 216, 70), (624, 246, 180) })
        {
            art.Fill("#2f6b42", Leaf(x, y, 28, 13, turn));
            art.Fill("#8fc066", Leaf(x, y, 24, 7, turn - 6));
        }
    }

    private static void PondBank(DrawingContext art)
    {
        // Rushes, a mossy bank and a dragonfly.
        for (var i = 0; i < 22; i++)
        {
            var x = i < 13 ? 70 + (i * 8) : 480 + ((i - 13) * 10);
            art.Fill(i % 3 == 0 ? "#8fae5a" : i % 3 == 1 ? "#55803f" : "#3a6238", Leaf(x, 130, 78 + (i * 31 % 48), 5, (i * 23 % 44) - 22));
        }

        foreach (var (x, y) in new[] { (112, 34), (150, 20), (530, 26) })
        {
            art.Stroke("#55803f", 3, $"M{x + 4} 130 C{x + 6} 90 {x + 2} 70 {x} {y + 20}");
            art.Stroke("#6b4024", 10, $"M{x} {y} C{x + 1} {y + 8} {x + 1} {y + 16} {x + 1} {y + 24}");
        }

        art.Stroke("#30000000", 22, $"M84 126 C150 72 250 96 330 80 C430 60 560 76 598 156 C626 236 594 306 604 366 C608 434 520 450 430 442 C340 434 260 454 170 448 C70 442 22 386 38 296 C46 226 30 176 84 126 Z");
        art.Stroke("#5d8a48", 18, $"{PondEdge}");
        art.Stroke("#8fb35e", 7, $"M76 116 C146 58 250 84 330 68 C430 48 560 60 604 144");
        art.Stroke("#2c5f8a", 4.5, $"M330 40 C346 34 364 30 384 30");
        art.Fill("#a0bfeaf2", Leaf(340, 36, 40, 10, -24));
        art.Fill("#a0bfeaf2", Leaf(348, 34, 40, 10, 18));
        art.Fill("#2c5f8a", Oval(327, 41, 5.5));
    }

    private static void PondInside(DrawingContext art)
    {
        art.Fill("#2a9aa8", "M20 220 C160 180 260 250 380 210 C480 180 560 220 630 200 V470 H20 Z");
        art.Fill("#0e5470", "M20 350 C160 310 280 380 400 340 C500 310 560 350 630 330 V470 H20 Z");

        // Two koi, circling.
        art.Fill("#ff7a34", "M150 250 C190 206 270 200 316 232 C340 226 356 212 366 196 C372 226 368 252 356 272 C342 262 330 256 316 254 C272 290 190 292 150 250 Z");
        art.Fill("#fff4ea", "M200 226 C228 216 262 220 276 236 C260 256 220 258 200 226 Z");
        art.Fill("#fff0e0", "M480 330 C446 372 366 378 322 350 C302 356 286 370 276 386 C270 358 274 332 286 314 C300 322 310 328 322 330 C364 292 444 290 480 330 Z");
        art.Fill("#ff5a30", "M430 318 C404 306 372 312 360 330 C378 348 416 346 430 318 Z");
        art.Fill("#7ac86a", Oval(500, 180, 52, 38));
        art.Fill("#58a85a", Oval(110, 360, 60, 40));
    }

    private static void PondLilies(DrawingContext art)
    {
        Pad(art, 566, 408, 58, 28, "#3f7f4a", "#67a85a");
        Pad(art, 494, 436, 40, 17, "#3a7446", "#5c9c54");
        Pad(art, 64, 400, 46, 23, "#3f7f4a", "#67a85a");
        Lily(art, 574, 402, 40);
        Lily(art, 62, 394, 27);
    }

    private static void Pad(DrawingContext art, double x, double y, double width, double height, string shade, string color)
    {
        art.Fill("#40002028", Oval(x + 2, y + 6, width, height));
        art.Fill(shade, Oval(x, y + 2, width, height));
        art.Fill(color, Oval(x, y - 1, width - 1, height - 1));
        for (var i = 0; i < 7; i++)
        {
            var angle = (i * 51 + 12) * Math.PI / 180;
            art.Stroke(shade, 1.4, $"M{x} {y} L{x + (Math.Cos(angle) * width * 0.86)} {y + (Math.Sin(angle) * height * 0.86)}");
        }
    }

    private static void Lily(DrawingContext art, double x, double y, double size)
    {
        foreach (var (turn, length, color) in new[] { (-84, 1.0, "#e87f9f"), (84, 1.0, "#e87f9f"), (-58, 1.0, "#f3a0b8"), (58, 1.0, "#f3a0b8"), (-34, 1.0, "#f9bccd"), (34, 1.0, "#f9bccd"), (0, 1.0, "#ffd9e2"), (-20, 0.72, "#fff0f3"), (20, 0.72, "#fff0f3") })
        {
            art.Fill(color, Leaf(x, y, size * length, size * 0.34, turn));
        }

        art.Fill("#ffce4a", Oval(x, y - 3, size * 0.16, size * 0.11));
    }
}

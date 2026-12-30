using Avalonia.Media;
using static T3Nudge.Themes.ObjectScene;
using static T3Nudge.Themes.Shapes;

namespace T3Nudge.Themes;

internal static class SportsTheme
{
    public static BoxTheme Create() => new(
        "Sports",
        "A winner's cup, a fan-shaped backboard, and a breaking wave.",
        Deck(
            new("Winner's cup", new(130, 68, 380, 248),
                "M92 44 C220 34 420 34 548 44 C568 48 564 90 560 150 C554 250 546 326 478 354 C426 370 370 374 320 374 C270 374 214 370 162 354 C94 326 86 250 80 150 C76 90 72 48 92 44 Z",
                On("#fff3d2", "#2c1c08", "#6a4a1c", "#7a3d0c", "#fff6e2", "#ffffff"))
            { Tones = ["#ffe39a", "#f0ac3a", "#c87a1c"], Frost = 0.5, Lettering = Print, Back = CupBack, Inside = CupInside, Front = CupFront },
            new("Backboard", new(122, 62, 396, 250),
                "M320 8 C470 8 590 50 612 150 C622 216 602 282 562 320 C540 342 500 346 460 346 C370 350 270 350 180 346 C140 346 100 342 78 320 C38 282 18 216 28 150 C50 50 170 8 320 8 Z",
                On("#f3f8fb", "#14202a", "#435664", "#c2410f", "#ffffff", "#ffffff"))
            { Tones = ["#4a78b0", "#8fb8dc"], Frost = 0.54, Inside = ArenaInside, Front = Hoop },
            new("Breaking wave", new(116, 164, 400, 248),
                "M26 440 C18 340 38 222 112 152 C182 84 300 62 396 42 C470 24 560 26 602 70 C626 100 624 136 606 152 C598 122 572 112 552 126 C526 150 534 250 558 330 C574 386 592 420 614 440 C520 456 420 436 320 448 C220 458 120 436 26 440 Z",
                On("#043a56", "#f2fcff", "#b8e6f0", "#ffd45a", "#0a3044", "#3c8ba2"))
            { Tones = ["#7fe0dc", "#1fa0b8", "#0c5a86"], Frost = 0.72, Back = WaveBack, Inside = WaveInside, Front = Foam }));

    private static void CupBack(DrawingContext art)
    {
        art.Stroke("#a86a18", 21, $"M94 84 C14 56 -4 176 46 232 C70 256 96 258 120 272 M546 84 C626 56 644 176 594 232 C570 256 544 258 520 272");
        art.Stroke("#f2c158", 15, $"M94 82 C18 56 2 174 48 228 C72 252 96 254 120 268 M546 82 C622 56 638 174 592 228 C568 252 544 254 520 268");
        art.Stroke("#ffe9b0", 4, $"M76 76 C24 72 14 156 44 206 M566 76 C610 74 624 130 608 176");
        art.Fill("#a86a18", "M286 364 C298 392 288 410 252 422 C300 430 340 430 388 422 C352 410 342 392 354 364 Z");
        art.Fill("#f2c158", "M286 364 C298 392 288 410 252 422 C280 426 310 426 326 424 C318 408 320 388 324 364 Z");
        art.Fill("#4a2614", "M206 426 C260 414 380 414 434 426 C446 438 446 452 434 456 C380 461 260 461 206 456 C194 452 194 438 206 426 Z");
        art.Fill("#7a4424", "M206 426 C260 414 380 414 434 426 C436 432 400 438 320 438 C240 438 204 432 206 426 Z");
    }

    private static void CupInside(DrawingContext art)
    {
        // Streamers falling in from the ceremony.
        art.Stroke("#f0503c", 24, $"M110 20 C180 90 90 150 170 210 C230 256 150 300 210 370");
        art.Stroke("#fff6d8", 28, $"M250 20 C330 80 230 140 310 200 C370 250 290 300 350 380");
        art.Stroke("#e8762c", 24, $"M400 20 C340 90 450 130 400 200 C360 260 460 290 420 370");
        art.Stroke("#4aa8b8", 22, $"M530 20 C470 100 560 150 500 220 C460 270 540 300 490 360");
        art.Fill("#ffffff", Oval(180, 90, 30, 22));
        art.Fill("#ffdf80", Oval(470, 150, 34, 28));
    }

    private static void CupFront(DrawingContext art)
    {
        art.Fill("#80fff8e0", "M92 44 C220 34 420 34 548 44 C520 56 430 60 320 60 C210 60 120 56 92 44 Z");
        art.Stroke("#a0ffffff", 7, $"M96 112 C96 170 102 226 116 270");

        // A ribbon looped round the foot.
        art.Fill("#a8281c", "M318 392 C286 372 246 380 246 398 C250 414 292 412 318 398 Z");
        art.Fill("#a8281c", "M322 392 C354 372 394 380 394 398 C390 414 348 412 322 398 Z");
        art.Fill("#d8503c", "M312 390 C290 380 262 382 256 392 C274 390 294 390 312 390 Z");
        art.Fill("#d8503c", "M328 390 C350 380 378 382 384 392 C366 390 346 390 328 390 Z");
        art.Fill("#a8281c", "M314 396 C306 418 296 434 278 446 C290 446 298 450 302 455 C318 440 324 418 324 398 Z");
        art.Fill("#a8281c", "M324 396 C334 418 344 434 362 446 C350 446 342 450 338 455 C322 440 316 418 318 398 Z");
        art.Fill("#c43c2c", Oval(320, 395, 11, 10));
    }

    private static void ArenaInside(DrawingContext art)
    {
        for (var i = 0; i < 70; i++)
        {
            art.Fill((i % 5) switch { 0 => "#ff7a45", 1 => "#ffd27a", 2 => "#2f5fa8", 3 => "#ffffff", _ => "#e84a5a" }, Oval(20 + (i * 71 % 600), 96 + (i * 23 % 100), 14));
        }

        for (var i = 0; i < 5; i++)
        {
            art.Fill("#fffdf0", Oval(110 + (i * 105), 46 - (i % 2 * 8), 36, 17));
        }

        art.Fill("#f0b06a", "M0 210 C200 188 440 188 640 210 V360 H0 Z");
        art.Fill("#e0602c", "M236 200 C290 194 350 194 404 200 C440 250 470 300 490 360 H150 C170 300 200 250 236 200 Z");
    }

    private static void Hoop(DrawingContext art)
    {
        art.Stroke("#80ffffff", 7, $"M50 190 C50 164 56 146 68 128");
        art.Fill("#8a2f0e", "M286 336 C308 332 332 332 354 336 C356 350 352 366 346 374 H294 C288 366 284 350 286 336 Z");
        art.Stroke("#a83a12", 7, $"M228 382 C228 358 412 358 412 382");

        // Cord that sags and swings a little.
        for (var i = 0; i <= 8; i++)
        {
            var top = 234 + (i * 21.5);
            var middle = 254 + (i * 17.5);
            var bottom = 274 + (i * 13.5);
            if (i > 0)
            {
                art.Stroke("#cfccc2", 2.8, $"M{top} 390 C{top - 4} 404 {middle - 12} 412 {middle - 17.5} 424 C{middle - 20} 436 {bottom - 4} 446 {bottom - 7} 457");
            }

            if (i < 8)
            {
                art.Stroke("#faf8f2", 2.8, $"M{top} 390 C{top + 4} 404 {middle + 12} 412 {middle + 17.5} 424 C{middle + 20} 436 {bottom + 6} 446 {bottom + 9} 457");
            }
        }

        art.Stroke("#d4501e", 8, $"M228 382 C228 406 412 406 412 382");
        art.Stroke("#ff9460", 2.4, $"M236 390 C254 402 340 404 384 396");
    }

    private static void WaveBack(DrawingContext art)
    {
        // The far wall of the barrel, seen through the hollow.
        art.Fill(Draft.Down("#2a90a8", "#0a4a70"), "M548 104 C606 120 626 170 630 250 C634 330 630 400 632 446 H520 C520 330 520 200 548 104 Z");
        art.Stroke("#60c0f0ec", 4, $"M574 150 C602 200 610 280 612 400 M556 180 C580 230 592 300 598 380");
        art.Fill("#ffb84a", Oval(172, 70, 42));
        art.Fill("#ffd98a", Oval(168, 66, 33));
        art.Stroke("#3a5566", 3, $"M262 34 C268 24 276 24 281 32 C287 23 296 23 302 31 M312 54 C317 47 323 47 327 53 C331 46 338 46 343 52");
    }

    private static void WaveInside(DrawingContext art)
    {
        art.Fill("#c8fff0", "M112 152 C240 60 440 20 620 60 C600 100 560 110 556 140 C440 110 260 130 60 300 Z");
        art.Fill("#0c6a98", "M0 330 C120 260 220 340 340 280 C440 230 540 260 640 220 V470 H0 Z");
        art.Fill("#084a78", "M0 400 C140 350 260 410 380 360 C480 320 560 350 640 320 V470 H0 Z");
        art.Stroke("#a8fff0", 12, $"M60 360 C120 230 260 150 470 130 M110 400 C180 290 320 210 540 200 M230 420 C310 330 430 280 590 290");

        // A board, carving across.
        art.Fill("#ff7a4a", "M300 340 C350 290 430 262 500 262 C470 320 380 366 310 366 C296 362 292 350 300 340 Z");
        art.Fill("#ffe07a", "M330 344 C370 306 430 284 476 276 C440 318 380 350 330 344 Z");
    }

    private static void Foam(DrawingContext art)
    {
        // Spray along the lip, then foam running out at the foot.
        art.Fill("#b8ecec", "M250 78 C320 48 392 34 440 24 C500 12 570 22 604 62 C630 92 632 128 612 156 C604 164 596 158 600 148 C590 152 584 144 590 134 C578 134 576 122 584 114 C568 112 566 98 574 90 C552 92 548 76 554 68 C534 74 520 66 520 56 C500 66 480 62 474 54 C452 66 430 64 420 56 C392 70 330 72 250 78 Z");
        art.Fill("#ffffff", "M270 70 C330 44 392 30 440 21 C500 10 568 20 600 58 C626 88 628 120 612 148 C606 144 604 138 608 130 C598 130 592 120 600 110 C586 108 582 96 590 86 C572 86 566 74 572 64 C552 66 540 58 542 48 C520 56 500 52 496 44 C472 54 452 52 444 45 C412 58 340 62 270 70 Z");
        foreach (var (x, y, size) in new[] { (604, 176, 6), (590, 192, 4), (612, 200, 3), (578, 170, 3.4), (242, 70, 5), (222, 84, 3.4), (258, 56, 3), (596, 218, 2.6) })
        {
            art.Fill("#ffffff", Oval(x, y, size));
        }

        art.Fill("#c4eef0", "M8 446 C10 422 34 420 46 430 C60 414 88 418 96 432 C116 420 140 428 150 438 C190 428 220 446 250 440 C290 430 330 448 370 438 C410 428 440 444 480 434 C500 418 530 424 542 432 C556 414 586 416 594 430 C616 420 634 434 632 450 C520 462 120 462 8 446 Z");
        art.Fill("#ffffff", "M8 450 C14 432 34 430 46 438 C62 426 86 428 94 440 C116 430 138 438 150 446 C190 438 220 452 250 447 C290 440 330 454 370 446 C410 438 440 451 480 443 C500 430 528 434 540 441 C556 426 584 428 592 440 C612 432 630 442 632 454 C520 463 120 463 8 450 Z");
        art.Stroke("#80ffffff", 7, $"M50 330 C54 290 62 262 76 236");
    }
}

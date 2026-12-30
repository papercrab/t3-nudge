using System.Text.Json;

namespace T3Nudge.Themes;

/// <summary>Asks an assistant the user already has to draw a theme.</summary>
/// <param name="Name">Shown to the user.</param>
/// <param name="Path">The program to run.</param>
internal sealed record ThemeMaker(string Name, string Path, bool IsClaude)
{
    private static readonly TimeSpan FirstPicture = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan EachExtraPicture = TimeSpan.FromMinutes(2.5);

    /// <summary>The assistants found on this computer.</summary>
    public static IReadOnlyList<ThemeMaker> FindAll()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        // Apps started from a menu on Linux often miss the folders a terminal adds to PATH.
        string[] places = [System.IO.Path.Combine(home, ".local", "bin"), System.IO.Path.Combine(home, ".bun", "bin"),
            System.IO.Path.Combine(home, ".volta", "bin"), System.IO.Path.Combine(home, ".npm-global", "bin"), "/usr/local/bin"];
        return new[] { ("Claude Code", "claude", true), ("Codex", "codex", false) }
            .Select(tool => (tool.Item1, Path: Command.Find(tool.Item2, places), tool.Item3))
            .Where(tool => tool.Path is not null)
            .Select(tool => new ThemeMaker(tool.Item1, tool.Path!, tool.Item3))
            .ToList();
    }

    /// <summary>The full request. Also works pasted into any other assistant.</summary>
    /// <param name="current">The theme to change, or null for a new one.</param>
    /// <param name="pictures">How many should take turns.</param>
    public static string Instructions(string wish, CustomTheme? current, int pictures)
    {
        var count = pictures == 1
            ? "Draw one picture, and leave out \"more\"."
            : $"Draw {pictures} pictures that take turns, one for each notification. The first is the theme itself. Put the other {pictures - 1} in \"more\". "
                + "All belong to the same theme, but each must be clearly different at a glance: another character, object, pose or place, not the same drawing in new colors. "
                + "Draw every one with the same care.";
        if (current is not null && current.Pictures.Count != pictures)
        {
            count += $" The theme has {current.Pictures.Count} now, so {(current.Pictures.Count < pictures ? "keep those and add new ones" : "keep the best")}.";
        }

        var task = current is null
            ? $"Draw a new theme from this description:\n<description>\n{wish}\n</description>"
            : $"Here is a theme:\n<theme>\n{current.Json}\n</theme>\nChange it as described, and keep the rest:\n<change>\n{wish}\n</change>";
        return $"{Format}\n\n{task}\n\n{count}\n\nAnswer with the JSON object only.";
    }

    /// <exception cref="ThemeFormatException"/>
    /// <exception cref="OperationCanceledException"/>
    public async Task<CustomTheme> MakeAsync(string wish, CustomTheme? current, int pictures, CancellationToken cancel)
    {
        // An empty folder, so the assistant has no project to read.
        var folder = System.IO.Directory.CreateTempSubdirectory("t3-nudge-").FullName;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        limit.CancelAfter(FirstPicture + ((pictures - 1) * EachExtraPicture));
        try
        {
            var request = Instructions(wish, current, pictures);
            var answer = await AskAsync(request, folder, limit.Token);
            try
            {
                return CustomTheme.Parse(answer);
            }
            catch (ThemeFormatException)
            {
                // One slip in a long answer spoils all of it. It seldom happens twice.
                return CustomTheme.Parse(await AskAsync(request, folder, limit.Token));
            }
        }
        catch (OperationCanceledException) when (!cancel.IsCancellationRequested)
        {
            throw new ThemeFormatException($"{Name} took too long. Try again, or ask for something simpler or fewer pictures.");
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException or JsonException)
        {
            throw new ThemeFormatException($"{Name} could not be started.");
        }
        finally
        {
            try
            {
                System.IO.Directory.Delete(folder, recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Still in use. The system clears its temporary folder.
            }
        }
    }

    // Both run without tools or write access: they are only asked for text. Codex ignores saved
    // settings, because a model saved there may not work outside its own app.
    private async Task<string> AskAsync(string prompt, string folder, CancellationToken cancel)
    {
        var answerFile = System.IO.Path.Combine(folder, "answer.txt");
        string[] arguments = IsClaude
            ? ["-p", "--model", "sonnet", "--output-format", "json", "--tools", "", "--strict-mcp-config", "--no-session-persistence"]
            : ["exec", "--ignore-user-config", "--sandbox", "read-only", "--skip-git-repo-check", "--ephemeral", "--color", "never", "--output-last-message", answerFile, "-"];
        var result = await Command.RunAsync(Path, arguments, prompt, start => start.WorkingDirectory = folder, cancel);
        if (!IsClaude)
        {
            return result.ExitCode == 0 && File.Exists(answerFile)
                ? await File.ReadAllTextAsync(answerFile, cancel)
                : throw Failed(result.Error);
        }

        if (result.Output.IndexOf('{') is var start && start < 0)
        {
            throw Failed(result.Error);
        }

        using var document = JsonDocument.Parse(result.Output[start..]);
        var answer = document.RootElement.TryGetProperty("result", out var text) ? text.GetString() ?? "" : "";
        return result.ExitCode == 0 && !(document.RootElement.TryGetProperty("is_error", out var error) && error.GetBoolean())
            ? answer
            : throw Failed(answer);
    }

    private ThemeFormatException Failed(string detail)
    {
        var line = detail.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).LastOrDefault() ?? "";
        return new($"{Name} could not make it. {(line.Length > 200 ? line[..200] : line)}".TrimEnd());
    }

    private const string Format = """
        You design pop-up themes for a desktop app. A theme is one JSON object with colors and flat vector shapes. Do not use tools.

        The canvas is 640 wide and 460 high, with y pointing down and a see-through background. The app draws a message box with rounded corners from (80,90) to (540,370), with text and buttons inside. You draw the character of the theme around it.
        - "behind" shapes are drawn before the box, so the box hides what overlaps it. Use them for parts that stick out: ears, tails, wings, wheels, leaves, rooftops.
        - "front" shapes are drawn after the box. Use them for details on or across its edge. Anything inside (114,100) to (506,360) is cut away, because the text is there.
        - Free space: above the box y 0 to 90, below it y 370 to 460, left x 0 to 80, right x 540 to 640. Keep every shape inside the canvas, with a margin of 6.

        Make the box itself part of the subject, such as the body of the animal or the side of the van, and make the subject easy to recognize. Shapes behind must reach at least 15 under the box so nothing floats. Use 12 to 45 shapes: large ones first, then shading and small details. Give the main shapes a dark outline 2 to 3 wide. Colors must look good on both light and dark desktops. Do not draw words or real logos.

        Format, with every color as #rrggbb:
        {
          "name": "Two or three words",
          "description": "One short sentence.",
          "corner": 40,
          "light": {"box": "#fff4e6", "outline": "#c2571a", "text": "#2b1a10", "muted": "#6e4a35", "button": "#c2571a", "buttonText": "#ffffff"},
          "dark": {"box": "#2b1a10", "outline": "#f08a4b", "text": "#fff4e6", "muted": "#d9b8a0", "button": "#f08a4b", "buttonText": "#2b1a10"},
          "behind": [{"path": "M110 120 L130 20 L210 110 Z", "fill": "#f08a4b", "stroke": "#5a2a10", "strokeWidth": 3}],
          "front": [{"ellipse": [320, 88, 14, 10], "fill": "#2b1a10"}],
          "more": [{"corner": 40, "behind": [], "front": []}]
        }
        A shape has either "path", which is SVG path data, or "ellipse", which is [center x, center y, radius x, radius y]. "fill", "stroke" and "strokeWidth" are optional, but a shape needs a fill or a stroke. "corner" is 0 to 64. "text" and "muted" must be easy to read on "box".
        "more" holds any further pictures. Each has its own "behind", "front" and "corner", and may have its own "light" and "dark" with all six colors. Without them it uses the first picture's colors. All the drawing rules apply to every picture.
        """;
}

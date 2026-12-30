using System.Text.Json;
using System.Text.RegularExpressions;

namespace T3Nudge;

/// <summary>Says in plain words what T3 is asking for.</summary>
/// <param name="Headline">Short enough to sit beside the theme link on the smallest card.</param>
/// <param name="Body">The request itself, or what to do when there is nothing safe to show.</param>
/// <param name="CanApprove">True only for a yes-or-no request whose full text is in <paramref name="Body"/>.</param>
internal sealed record RequestMessage(string Headline, string Body, bool CanApprove = false)
{
    private const int MaxBodyLength = 4000;

    private static readonly Regex Sensitive = new(
        @"(?i)password|token|secret|api[_ -]?key|bearer |private key|recovery code",
        RegexOptions.Compiled);

    // Invisible and direction-changing characters can make text look like something it is not.
    private static readonly Regex Misleading = new(@"[\p{Cc}\p{Cf}\p{Zl}\p{Zp}-[\r\n\t]]", RegexOptions.Compiled);

    /// <summary>One of each, for the test pop-up.</summary>
    public static readonly IReadOnlyList<RequestMessage> Samples =
    [
        For("command", """{"prompt":"npm test"}"""),
        For("user_input", """{"questions":[{"question":"Which color should the button be?"}]}"""),
        For("file-change", """{"prompt":"src/homepage.css"}"""),
        For("mcp-elicitation", """{"appName":"Calendar","prompt":"Create an event for Friday?"}"""),
        For("secret_request", """{"label":"GitHub sign-in"}"""),
        For("link_request", """{"reason":"Link your Ubuntu computer so the project can run there."}"""),
    ];

    /// <param name="kind">A runtime request kind, or the type of a waiting turn item.</param>
    /// <param name="payloadJson">The turn item T3 shows for the request. May be empty.</param>
    public static RequestMessage For(string kind, string payloadJson)
    {
        using var document = Parse(payloadJson);
        var item = document.RootElement;
        return kind switch
        {
            "command" => Approval("Wants to run a command", item, "Open T3 to see the command."),
            "file-change" => Approval("Wants to change files", item, "Open T3 to see the changes."),
            "file-read" => Approval("Wants to read a file", item, "Open T3 to see which file."),
            "permission" => Approval("Needs your permission", item, "Open T3 to see what it needs."),
            "mcp-elicitation" when item.TryGetProperty("pushHooks", out var push) => Push(item, push),
            "mcp-elicitation" => App(item),
            "user_input" => Question(item),
            "link_request" => new("Wants to link a computer", Safe(Text(item, "reason")) ?? "Open T3 to choose a computer."),
            "handoff_request" => new(
                "Wants to switch computers",
                Safe(Text(item, "label")) is { } computer
                    ? $"Move this thread to {computer}? Choose in T3."
                    : "Move this thread to another computer? Choose in T3."),
            "feedback_request" => new("Wants to send T3 feedback", "Review the report in T3. Nothing is sent until you approve it."),

            // The label names what is wanted, such as "GitHub sign-in". It is never the secret itself.
            "secret_request" => new(
                "Needs a sign-in or secret",
                Text(item, "label") is { } label ? $"{label}\nEnter it in T3, not here." : "Open T3 to see what it needs."),
            _ => new("Needs your attention", Detail(item, "Open T3 to see the request.")),
        };
    }

    private static RequestMessage App(JsonElement item)
    {
        var message = Approval("An app needs your OK", item, "Open T3 to see the request.");
        return Text(item, "appName") is { } app ? message with { Body = $"{app}: {message.Body}" } : message;
    }

    private static RequestMessage Approval(string headline, JsonElement item, string fallback)
    {
        var full = string.Join("\n", Details(item));
        var body = Detail(item, fallback);
        return new(headline, body, body == full && !Misleading.IsMatch(full) && OffersPlainApproval(item));
    }

    // T3 lists the answers when they differ from the usual ones. Leave it to T3 when a
    // simple yes and a simple no are not both among them, or the yes comes with a warning.
    private static bool OffersPlainApproval(JsonElement item) =>
        !item.TryGetProperty("options", out var options)
        || (options.ValueKind == JsonValueKind.Array
            && options.EnumerateArray().Any(option => Text(option, "decision") == "accept" && Text(option, "warning") is null)
            && options.EnumerateArray().Any(option => Text(option, "decision") == "decline"));

    private static RequestMessage Push(JsonElement item, JsonElement push)
    {
        var branch = Text(push, "branch");
        var target = branch is null ? "Push code to the remote?" : $"Push to {branch}?";
        return new("Wants to push code", Safe($"{target} This also runs the project's Git hooks.") ?? Hidden);
    }

    private static RequestMessage Question(JsonElement item)
    {
        var questions = item.TryGetProperty("questions", out var list) && list.ValueKind == JsonValueKind.Array
            ? list.EnumerateArray().Select(question => Text(question, "question")).OfType<string>().ToList()
            : [];
        return questions.Count switch
        {
            0 => new("Has a question for you", "Open T3 to answer it."),
            1 => new("Has a question for you", Safe(questions[0]) ?? Hidden),
            _ => new($"Has {questions.Count} questions for you", Safe($"First: {questions[0]}") ?? Hidden),
        };
    }

    private const string Hidden = "The details may include a secret, so they are hidden here. Review in T3.";

    private static string Detail(JsonElement item, string fallback)
    {
        var parts = Details(item);
        return parts.Count == 0 ? fallback : Safe(string.Join("\n", parts)) ?? Hidden;
    }

    private static List<string> Details(JsonElement item) =>
        new[] { Text(item, "prompt"), Text(item, "reason") }.OfType<string>().Distinct().ToList();

    /// <summary>Returns null for missing text, and for text that looks like it holds a secret.</summary>
    private static string? Safe(string? text) =>
        text is null || Sensitive.IsMatch(text) ? null
        : text.Length > MaxBodyLength ? text[..MaxBodyLength]
        : text;

    private static string? Text(JsonElement item, string name) =>
        item.ValueKind == JsonValueKind.Object
        && item.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString()?.Trim() is { Length: > 0 } text
            ? text
            : null;

    private static JsonDocument Parse(string json)
    {
        try
        {
            var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                return document;
            }

            document.Dispose();
        }
        catch (JsonException)
        {
        }

        return JsonDocument.Parse("{}");
    }
}

using System.Text.Json;
using System.Text.RegularExpressions;

namespace T3Nudge;

/// <summary>Says in plain words what T3 is asking for.</summary>
/// <param name="Headline">Short enough to sit beside the theme link on the smallest card.</param>
/// <param name="Body">The request itself, or what to do when there is nothing safe to show.</param>
internal sealed record RequestMessage(string Headline, string Body)
{
    private const int MaxBodyLength = 850;

    private static readonly Regex Sensitive = new(
        @"(?i)password|token|secret|api[_ -]?key|bearer |private key|recovery code",
        RegexOptions.Compiled);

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
            "command" => new("Wants to run a command", Detail(item, "Open T3 to see the command.")),
            "file-change" => new("Wants to change files", Detail(item, "Open T3 to see the changes.")),
            "file-read" => new("Wants to read a file", Detail(item, "Open T3 to see which file.")),
            "permission" => new("Needs your permission", Detail(item, "Open T3 to see what it needs.")),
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
        var detail = Detail(item, "Open T3 to see the request.");
        return new("An app needs your OK", Text(item, "appName") is { } app ? $"{app}: {detail}" : detail);
    }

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
        var parts = new[] { Text(item, "prompt"), Text(item, "reason") }.OfType<string>().Distinct().ToList();
        return parts.Count == 0 ? fallback : Safe(string.Join("\n", parts)) ?? Hidden;
    }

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

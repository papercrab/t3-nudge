using System.Text.Json;

namespace T3Nudge.Themes;

/// <summary>A theme someone shared.</summary>
/// <param name="Page">Where people can vote for it.</param>
internal sealed record CommunityTheme(CustomTheme Theme, int Votes, Uri Page);

/// <summary>Top themes people shared as GitHub issues. Only ones the project owner has labeled are listed.</summary>
internal static class CommunityThemes
{
    /// <summary>GitHub takes 65,536 in one post. This leaves room for the rest of the form.</summary>
    public const int MostLetters = 64_000;

    private const string Repository = "papercrab/t3-nudge";
    private const string ApprovedLabel = "community-theme";
    private const int Most = 10;

    public static Uri SharePage(string name) =>
        new($"https://github.com/{Repository}/issues/new?template=share-theme.yml&title={Uri.EscapeDataString("Theme: " + name)}");

    /// <summary>Most votes first.</summary>
    /// <exception cref="HttpRequestException"/>
    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="JsonException"/>
    public static async Task<IReadOnlyList<CommunityTheme>> LoadAsync(CancellationToken cancel)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15), MaxResponseContentBufferSize = 16_000_000 };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("T3Nudge");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return Read(await client.GetStringAsync(
            $"https://api.github.com/repos/{Repository}/issues?state=open&labels={ApprovedLabel}&per_page=100", cancel));
    }

    public static IReadOnlyList<CommunityTheme> Read(string json)
    {
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Expected a list.");
        }

        return document.RootElement.EnumerateArray()
            .Select(ReadOne)
            .OfType<CommunityTheme>()
            .OrderByDescending(theme => theme.Votes)
            .Take(Most)
            .ToList();
    }

    // Anything that is not a usable theme is left out.
    private static CommunityTheme? ReadOne(JsonElement issue)
    {
        try
        {
            if (issue.TryGetProperty("pull_request", out _))
            {
                return null;
            }

            var theme = CustomTheme.Parse(issue.GetProperty("body").GetString() ?? "");
            if (theme.Credit is null)
            {
                theme = theme.With(theme.Name, theme.Description, issue.GetProperty("user").GetProperty("login").GetString(), theme.Collection);
            }

            return new(
                theme,
                issue.GetProperty("reactions").GetProperty("+1").GetInt32(),
                new Uri($"https://github.com/{Repository}/issues/{issue.GetProperty("number").GetInt32()}"));
        }
        catch (Exception e) when (e is ThemeFormatException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            return null;
        }
    }
}

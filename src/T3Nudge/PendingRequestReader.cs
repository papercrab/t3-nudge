using Microsoft.Data.Sqlite;

namespace T3Nudge;

/// <param name="Title">The T3 thread that is waiting.</param>
/// <param name="Kind">What it wants, such as "Wants to run a command".</param>
internal sealed record PendingRequest(string Id, string Title, string Kind, string Body);

internal static class PendingRequestReader
{
    // Approvals and questions. T3 handles auth_refresh and dynamic_tool_call without the
    // user, so they are left out. The turn item holds the text T3 shows for the request.
    private const string RuntimeQuery = """
        select r.runtime_request_id, t.title, r.kind, i.payload_json
        from orchestration_v2_projection_runtime_requests r
        join orchestration_v2_projection_threads t on t.thread_id = r.thread_id
        left join orchestration_v2_projection_turn_items i
          on i.thread_id = r.thread_id
         and i.type in ('approval_request', 'user_input_request')
         and json_extract(i.payload_json, '$.requestId') = r.runtime_request_id
        where r.status = 'pending'
          and r.kind not in ('auth_refresh', 'dynamic_tool_call')
          and t.deleted_at is null
          and t.archived_at is null
        order by r.created_at
        """;

    // Cards an agent puts in the thread. These have no runtime request.
    private const string CardQuery = """
        select i.turn_item_id, t.title, i.type, i.payload_json
        from orchestration_v2_projection_turn_items i
        join orchestration_v2_projection_threads t on t.thread_id = i.thread_id
        where i.status = 'waiting'
          and i.type in ('link_request', 'secret_request', 'handoff_request', 'feedback_request')
          and t.deleted_at is null
          and t.archived_at is null
        order by i.updated_at
        """;

    // Same location on Windows and Linux. T3CODE_HOME is T3's own override.
    public static string DefaultDatabasePath { get; } = Path.Combine(
        Environment.GetEnvironmentVariable("T3CODE_HOME") is { Length: > 0 } home
            ? home
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".t3"),
        "userdata",
        "statev2.sqlite");

    public static List<PendingRequest> Read(string databasePath)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
        }.ToString();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        return Query(connection, RuntimeQuery)
            .Concat(Query(connection, CardQuery))
            .DistinctBy(request => request.Id)
            .ToList();
    }

    private static List<PendingRequest> Query(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 1;
        using var reader = command.ExecuteReader();

        var requests = new List<PendingRequest>();
        while (reader.Read())
        {
            var message = RequestMessage.For(Text(reader, 2), Text(reader, 3));
            requests.Add(new(reader.GetString(0), Text(reader, 1), message.Headline, message.Body));
        }

        return requests;
    }

    private static string Text(SqliteDataReader reader, int column) =>
        reader.IsDBNull(column) ? "" : reader.GetString(column);
}

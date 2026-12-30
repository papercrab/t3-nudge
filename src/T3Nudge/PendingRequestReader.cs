using Microsoft.Data.Sqlite;

namespace T3Nudge;

/// <param name="Title">The T3 thread that is waiting.</param>
/// <param name="Kind">What it wants, such as "Wants to run a command".</param>
/// <param name="CanApprove">True when the pop-up shows everything needed to answer yes or no from there.</param>
internal sealed record PendingRequest(string Id, string ThreadId, string Title, string Kind, string Body, bool CanApprove);

internal static class PendingRequestReader
{
    // Approvals and questions. T3 handles auth_refresh and dynamic_tool_call without the
    // user, so they are left out. The turn item holds the text T3 shows for the request.
    private const string RuntimeQuery = """
        select r.runtime_request_id, t.title, r.kind, i.payload_json, r.thread_id,
               json_extract(r.payload_json, '$.responseCapability.type') = 'live'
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

    // Cards an agent puts in the thread. T3 can leave these "waiting" for good, so follow
    // its own rule for when they stop asking: a sign-in lasts as long as its run, and the
    // others until the user writes again or a later run completes.
    private const string CardQuery = """
        select i.turn_item_id, t.title, i.type, i.payload_json, i.thread_id, 0
        from orchestration_v2_projection_turn_items i
        join orchestration_v2_projection_threads t on t.thread_id = i.thread_id
        where i.status = 'waiting'
          and i.type in ('link_request', 'secret_request', 'handoff_request', 'feedback_request')
          and t.deleted_at is null
          and t.archived_at is null
          and case when i.type = 'secret_request' then exists (
              select 1 from orchestration_v2_projection_runs r
              where r.thread_id = i.thread_id
                and r.run_id = i.run_id
                and r.status in ('preparing', 'starting', 'running', 'waiting'))
            else not exists (
              select 1 from orchestration_v2_projection_runs r
              where r.thread_id = i.thread_id
                and r.status = 'completed'
                and r.requested_at > coalesce(json_extract(i.payload_json, '$.startedAt'), i.updated_at))
            and not exists (
              select 1 from orchestration_v2_projection_messages m
              where m.thread_id = i.thread_id
                and m.role = 'user'
                and m.updated_at > coalesce(json_extract(i.payload_json, '$.startedAt'), i.updated_at)
                and json_extract(m.payload_json, '$.createdBy') = 'user')
            end
        order by i.updated_at
        """;

    // Same location on Windows and Linux. T3CODE_HOME is T3's own override.
    public static string T3Home { get; } =
        Environment.GetEnvironmentVariable("T3CODE_HOME") is { Length: > 0 } home
            ? home
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".t3");

    public static string DefaultDatabasePath { get; } = Path.Combine(T3Home, "userdata", "statev2.sqlite");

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
            var isLive = !reader.IsDBNull(5) && reader.GetInt64(5) == 1;
            requests.Add(new(
                reader.GetString(0), Text(reader, 4), Text(reader, 1), message.Headline, message.Body, message.CanApprove && isLive));
        }

        return requests;
    }

    private static string Text(SqliteDataReader reader, int column) =>
        reader.IsDBNull(column) ? "" : reader.GetString(column);
}

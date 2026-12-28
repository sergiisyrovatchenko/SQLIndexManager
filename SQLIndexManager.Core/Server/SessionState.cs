using System;
using System.Linq;

namespace SQLIndexManager {

  // What the server says of a session at work: what it runs, who holds it up and whom it holds up
  public sealed class SessionState {

    public short SessionId;
    public string Query;

    // null: nobody. Below 0: no session, but a transaction left by a distributed one and the like
    public short? BlockedBy;
    public string WaitType;
    public DateTime WaitsSinceUtc;

    // "sleeping": it only keeps a transaction open, the query is its last one, not always the one that took the lock
    public string BlockingStatus;
    public string BlockingQuery;
    public string BlockingLogin;
    public string BlockingHost;
    public string BlockingProgram;

    public TimeSpan Waits => DateTime.UtcNow - WaitsSinceUtc;

    // How many sessions wait for this one, with those that wait for them in turn, and the one that has waited for it the longest
    public int Blocks;
    public short BlockedSession;
    public DateTime BlockedSinceUtc;
    public string BlockedQuery;
    public string BlockedLogin;
    public string BlockedHost;
    public string BlockedProgram;

    public TimeSpan BlockedWaits => DateTime.UtcNow - BlockedSinceUtc;

    // "3 sessions, session 70 for 00:00:12 (app, PC, SSMS)"
    public string DescribeBlocked() => $"{BlocksText}, session {BlockedSession} for {BlockedWaits:hh\\:mm\\:ss} ({Who(BlockedLogin, BlockedHost, BlockedProgram)})";

    // "blocked by session 60, blocks 3 sessions"; null: neither
    public string BlockText =>
      BlockedBy == null && Blocks == 0 ? null : string.Join(", ", new[] { BlockedBy == null ? null : $"blocked by session {BlockedBy}", Blocks == 0 ? null : $"blocks {BlocksText}" }.Where(_ => _ != null));

    // "3 sessions", "1 session"
    public string BlocksText => $"{Blocks} session{(Blocks == 1 ? "" : "s")}";

    // Its query, the one that blocks it and the one it blocks, as a script with the rest in comments
    public string ToScript(int maxQuery = int.MaxValue) {
      string script = $"-- Session {SessionId}{(BlockedBy == null ? "" : $" waits {Waits:hh\\:mm\\:ss} ({WaitType})")}\n{Cut(Query, maxQuery)}";
      if (BlockedBy != null)
        script += $"\n\n-- Blocked by session {BlockedBy}: {Who(BlockingStatus == "sleeping" ? "sleeping, its last query" : BlockingStatus, BlockingLogin, BlockingHost, BlockingProgram)}\n{Cut(BlockingQuery, maxQuery)}";
      if (Blocks > 0)
        script += $"\n\n-- Blocks {BlocksText}, session {BlockedSession} for {BlockedWaits:hh\\:mm\\:ss}: {Who(BlockedLogin, BlockedHost, BlockedProgram)}\n{Cut(BlockedQuery, maxQuery)}";
      return script;
    }

    private static string Who(params string[] parts) => string.Join(", ", parts.Where(_ => !string.IsNullOrWhiteSpace(_)));

    private static string Cut(string query, int length) =>
      query == null ? "-- its query is not known" : query.Length > length ? query.Truncate(length) + "\n..." : query;

  }

}

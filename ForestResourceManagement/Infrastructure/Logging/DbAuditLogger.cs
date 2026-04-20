using ForestResourceManagement.Models;
using Microsoft.Extensions.Logging;

namespace ForestResourceManagement.Infrastructure.Logging;

/// <summary>
/// Writes audit entries to <see cref="LogTable"/> and mirrors them to the standard logger.
/// </summary>
public sealed class DbAuditLogger : IAuditLogger
{
    private readonly FrdbContext _db;
    private readonly ILogger<DbAuditLogger> _log;

    public DbAuditLogger(FrdbContext db, ILogger<DbAuditLogger> log)
    {
        _db = db;
        _log = log;
    }

    public void Log(string username, string action) => Log(username, action, null);

    public void Log(string username, string action, string? detail)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        var safeUser = string.IsNullOrWhiteSpace(username) ? "(anonymous)" : username;
        // NOTE: LogIndex is not IDENTITY in the current schema (see plan/03-database.md #5).
        // Falling back to Max+1 is still race-prone — migrate to IDENTITY or drop the column.
        var nextIndex = (_db.LogTables.Max(x => (int?)x.LogIndex) ?? 0) + 1;
        var entry = new LogTable
        {
            LogId = Guid.NewGuid(),
            LogIndex = nextIndex,
            LogType = Truncate(action, 256),
            LogEvent = $"{DateTime.UtcNow:u} | {safeUser} | {action}{(detail is null ? string.Empty : " | " + detail)}",
        };
        try
        {
            _db.LogTables.Add(entry);
            _db.SaveChanges();
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Failed to persist audit log for {User} / {Action}", safeUser, action);
        }
        _log.LogInformation("[AUDIT] {User} {Action} {Detail}", safeUser, action, detail ?? string.Empty);
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max];
}

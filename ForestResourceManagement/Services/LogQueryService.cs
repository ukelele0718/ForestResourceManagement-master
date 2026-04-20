using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.Services;

public sealed class LogQueryService : ILogQueryService
{
    private readonly FrdbContext _db;

    public LogQueryService(FrdbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<LogTable> Recent(int take = 500) =>
        _db.LogTables.AsNoTracking()
            .OrderByDescending(l => l.LogIndex)
            .Take(take)
            .ToList();

    public IReadOnlyList<LogTable> Search(string term, int take = 500)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return Recent(take);
        }

        var like = $"%{term.Trim()}%";
        return _db.LogTables.AsNoTracking()
            .Where(l => EF.Functions.Like(l.LogEvent!, like) || EF.Functions.Like(l.LogType, like))
            .OrderByDescending(l => l.LogIndex)
            .Take(take)
            .ToList();
    }
}

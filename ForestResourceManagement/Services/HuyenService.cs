using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.Services;

public sealed class HuyenService : IHuyenService
{
    private readonly FrdbContext _db;
    private readonly IAuditLogger _audit;

    public HuyenService(FrdbContext db, IAuditLogger audit)
    {
        _db = db;
        _audit = audit;
    }

    public IReadOnlyList<HuyenTable> List() =>
        _db.HuyenTables.AsNoTracking().OrderBy(h => h.TenHuyen).ToList();

    public IReadOnlyList<HuyenTable> Search(string term, int take = 100)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return _db.HuyenTables.AsNoTracking()
                .OrderBy(h => h.TenHuyen)
                .Take(take)
                .ToList();
        }

        var like = $"%{term.Trim()}%";
        return _db.HuyenTables.AsNoTracking()
            .Where(h => EF.Functions.Like(h.TenHuyen, like))
            .OrderBy(h => h.TenHuyen)
            .Take(take)
            .ToList();
    }

    public HuyenTable Create(string name, string? info, string actingUser)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmed = name.Trim();
        if (trimmed.Length > 256)
        {
            throw new ArgumentException("TenHuyen must be <= 256 characters.", nameof(name));
        }

        var huyen = new HuyenTable { TenHuyen = trimmed, Info = info };
        _db.HuyenTables.Add(huyen);
        _db.SaveChanges();
        _audit.Log(actingUser, "Huyen created", trimmed);
        return huyen;
    }

    public void Update(HuyenTable huyen, string actingUser)
    {
        ArgumentNullException.ThrowIfNull(huyen);
        ArgumentException.ThrowIfNullOrWhiteSpace(huyen.TenHuyen);

        _db.HuyenTables.Update(huyen);
        _db.SaveChanges();
        _audit.Log(actingUser, "Huyen updated", huyen.TenHuyen);
    }

    public void Delete(int huyenId, string actingUser)
    {
        var huyen = _db.HuyenTables.FirstOrDefault(h => h.HuyenId == huyenId);
        if (huyen is null) return;

        var xas = _db.XaTables.Where(x => x.HuyenId == huyenId).ToList();
        _db.XaTables.RemoveRange(xas);
        _db.HuyenTables.Remove(huyen);
        _db.SaveChanges();
        _audit.Log(actingUser, "Huyen deleted", $"{huyen.TenHuyen} (and {xas.Count} xas)");
    }
}

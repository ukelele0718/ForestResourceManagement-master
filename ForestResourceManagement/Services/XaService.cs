using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.Services;

public sealed class XaService : IXaService
{
    private readonly FrdbContext _db;
    private readonly IAuditLogger _audit;

    public XaService(FrdbContext db, IAuditLogger audit)
    {
        _db = db;
        _audit = audit;
    }

    public IReadOnlyList<XaTable> ListByHuyen(int huyenId) =>
        _db.XaTables.AsNoTracking()
            .Where(x => x.HuyenId == huyenId)
            .OrderBy(x => x.TenXa)
            .ToList();

    public IReadOnlyList<XaTable> Search(int huyenId, string term, int take = 100)
    {
        var q = _db.XaTables.AsNoTracking().Where(x => x.HuyenId == huyenId);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var like = $"%{term.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TenXa, like));
        }

        return q.OrderBy(x => x.TenXa).Take(take).ToList();
    }

    public XaTable Create(int huyenId, string name, string? info, string actingUser)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!_db.HuyenTables.Any(h => h.HuyenId == huyenId))
        {
            throw new InvalidOperationException($"Huyen {huyenId} does not exist.");
        }

        var xa = new XaTable { TenXa = name.Trim(), Info = info, HuyenId = huyenId };
        _db.XaTables.Add(xa);
        _db.SaveChanges();
        _audit.Log(actingUser, "Xa created", $"{xa.TenXa} / Huyen={huyenId}");
        return xa;
    }

    public void Update(XaTable xa, string actingUser)
    {
        ArgumentNullException.ThrowIfNull(xa);
        ArgumentException.ThrowIfNullOrWhiteSpace(xa.TenXa);
        _db.XaTables.Update(xa);
        _db.SaveChanges();
        _audit.Log(actingUser, "Xa updated", xa.TenXa);
    }

    public void Delete(int xaId, string actingUser)
    {
        var xa = _db.XaTables.FirstOrDefault(x => x.XaId == xaId);
        if (xa is null) return;
        _db.XaTables.Remove(xa);
        _db.SaveChanges();
        _audit.Log(actingUser, "Xa deleted", xa.TenXa);
    }
}

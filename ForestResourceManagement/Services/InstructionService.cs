using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.Services;

public sealed class InstructionService : IInstructionService
{
    private readonly FrdbContext _db;
    private readonly IAuditLogger _audit;

    public InstructionService(FrdbContext db, IAuditLogger audit)
    {
        _db = db;
        _audit = audit;
    }

    public IReadOnlyList<InstructionTable> List() =>
        _db.InstructionTables.AsNoTracking().OrderBy(i => i.InstructionName).ToList();

    public InstructionTable? Get(int id) =>
        _db.InstructionTables.AsNoTracking().FirstOrDefault(i => i.InstructionId == id);

    public InstructionTable Create(string name, string? content, string actingUser)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var entity = new InstructionTable
        {
            InstructionName = name.Trim(),
            InstructionContent = content,
        };
        _db.InstructionTables.Add(entity);
        _db.SaveChanges();
        _audit.Log(actingUser, "Instruction created", entity.InstructionName);
        return entity;
    }

    public void Delete(int id, string actingUser)
    {
        var ins = _db.InstructionTables.FirstOrDefault(i => i.InstructionId == id);
        if (ins is null) return;
        _db.InstructionTables.Remove(ins);
        _db.SaveChanges();
        _audit.Log(actingUser, "Instruction deleted", ins.InstructionName);
    }
}

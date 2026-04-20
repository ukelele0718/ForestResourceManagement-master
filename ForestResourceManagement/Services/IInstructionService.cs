using ForestResourceManagement.Models;

namespace ForestResourceManagement.Services;

public interface IInstructionService
{
    public IReadOnlyList<InstructionTable> List();
    public InstructionTable? Get(int id);
    public InstructionTable Create(string name, string? content, string actingUser);
    public void Delete(int id, string actingUser);
}

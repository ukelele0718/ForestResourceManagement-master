using ForestResourceManagement.Models;

namespace ForestResourceManagement.Services;

public interface ILogQueryService
{
    public IReadOnlyList<LogTable> Recent(int take = 500);
    public IReadOnlyList<LogTable> Search(string term, int take = 500);
}

using ForestResourceManagement.Models;

namespace ForestResourceManagement.Services;

public interface IXaService
{
    public IReadOnlyList<XaTable> ListByHuyen(int huyenId);
    public IReadOnlyList<XaTable> Search(int huyenId, string term, int take = 100);
    public XaTable Create(int huyenId, string name, string? info, string actingUser);
    public void Update(XaTable xa, string actingUser);
    public void Delete(int xaId, string actingUser);
}

using ForestResourceManagement.Models;

namespace ForestResourceManagement.Services;

public interface IHuyenService
{
    public IReadOnlyList<HuyenTable> List();
    public IReadOnlyList<HuyenTable> Search(string term, int take = 100);
    public HuyenTable Create(string name, string? info, string actingUser);
    public void Update(HuyenTable huyen, string actingUser);
    public void Delete(int huyenId, string actingUser);
}

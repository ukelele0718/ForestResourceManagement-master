using FluentAssertions;
using ForestResourceManagement.Infrastructure.Logging;
using ForestResourceManagement.Models;
using ForestResourceManagement.Services;
using ForestResourceManagement.UnitTests.Helpers;
using NSubstitute;

namespace ForestResourceManagement.UnitTests.Services;

public class HuyenServiceTests
{
    private readonly FrdbContext _db = TestDbFactory.NewInMemory();
    private readonly IAuditLogger _audit = Substitute.For<IAuditLogger>();
    private readonly HuyenService _sut;

    public HuyenServiceTests()
    {
        _sut = new HuyenService(_db, _audit);
    }

    [Fact]
    public void Create_ShouldTrimAndPersist()
    {
        var huyen = _sut.Create("  Mê Linh  ", info: null, actingUser: "tester");

        huyen.TenHuyen.Should().Be("Mê Linh");
        _db.HuyenTables.Should().ContainSingle(h => h.TenHuyen == "Mê Linh");
        _audit.Received().Log("tester", "Huyen created", "Mê Linh");
    }

    [Fact]
    public void Create_ShouldThrow_OnBlankName()
    {
        Action act = () => _sut.Create("   ", null, "tester");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Delete_ShouldCascadeXas()
    {
        var huyen = _sut.Create("Ba Vì", null, "tester");
        _db.XaTables.Add(new XaTable { HuyenId = huyen.HuyenId, TenXa = "Xã A", Info = null });
        _db.XaTables.Add(new XaTable { HuyenId = huyen.HuyenId, TenXa = "Xã B", Info = null });
        _db.SaveChanges();

        _sut.Delete(huyen.HuyenId, "tester");

        _db.HuyenTables.Should().BeEmpty();
        _db.XaTables.Should().BeEmpty();
    }
}

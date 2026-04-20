using ForestResourceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ForestResourceManagement.UnitTests.Helpers;

internal static class TestDbFactory
{
    public static FrdbContext NewInMemory()
    {
        var options = new DbContextOptionsBuilder<FrdbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;
        return new FrdbContext(options);
    }
}

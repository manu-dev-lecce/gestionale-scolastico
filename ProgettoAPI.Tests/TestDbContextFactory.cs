using Microsoft.EntityFrameworkCore;
using ProgettoAPI.DL.Data;

namespace ProgettoAPI.Tests
{
    internal static class TestDbContextFactory
    {
        public static ScuolaContext Create()
        {
            var options = new DbContextOptionsBuilder<ScuolaContext>()
                .UseInMemoryDatabase(databaseName: $"ScuolaTestDb_{Guid.NewGuid()}")
                .Options;

            return new ScuolaContext(options);
        }
    }
}

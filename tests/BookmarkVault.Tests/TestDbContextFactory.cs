using BookmarkVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookmarkVault.Tests;

/// <summary>
/// Provides fresh in-memory AppDbContext instances for unit tests.
/// Each call to CreateContext() gets a unique database so tests are fully isolated.
/// </summary>
public static class TestDbContextFactory
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}

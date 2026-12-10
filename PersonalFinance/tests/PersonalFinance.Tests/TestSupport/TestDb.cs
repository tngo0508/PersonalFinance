using Microsoft.EntityFrameworkCore;
using PersonalFinance.Data;
using PersonalFinance.Data.Entities;

namespace PersonalFinance.Tests.TestSupport;

/// <summary>
/// Creates the <see cref="AppDbContext"/> a service test runs against: EF Core's InMemory provider, so no database
/// server is needed. Remember that InMemory runs queries Azure SQL cannot; see <see cref="AzureSqlTranslation"/>.
/// </summary>
internal static class TestDb
{
    /// <summary>A context on a new, empty database of its own, so tests cannot see each other's rows.</summary>
    public static AppDbContext CreateContext() => CreateContext($"Test_{Guid.NewGuid():N}");

    /// <summary>
    /// A context on the database called <paramref name="databaseName"/>. Two contexts created with the same name
    /// share their rows, which is how a test reads back what another context saved.
    /// </summary>
    public static AppDbContext CreateContext(string databaseName)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        return new AppDbContext(options);
    }

    /// <summary>A context on a new database that already holds <paramref name="rates"/>, for currency tests.</summary>
    public static AppDbContext CreateContext(params ExchangeRate[] rates)
    {
        AppDbContext db = CreateContext();
        db.ExchangeRates.AddRange(rates);
        db.SaveChanges();
        return db;
    }
}

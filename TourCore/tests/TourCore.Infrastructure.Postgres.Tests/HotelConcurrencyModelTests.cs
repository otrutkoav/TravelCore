using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Hotels.Entities;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("EFModel")]
public sealed class HotelConcurrencyModelTests
{
    [TestMethod]
    public void Hotel_revision_is_an_optimistic_concurrency_token()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);

        var revision = context.Model.FindEntityType(typeof(Hotel))
            ?.FindProperty(nameof(Hotel.Revision));

        Assert.IsNotNull(revision);
        Assert.IsTrue(revision.IsConcurrencyToken);
    }

    [TestMethod]
    public void Hotel_revision_migration_is_registered()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);

        Assert.IsTrue(
            context.Database.GetMigrations()
                .Any(migration => migration.EndsWith("_AddHotelRevision", StringComparison.Ordinal)));
    }
}

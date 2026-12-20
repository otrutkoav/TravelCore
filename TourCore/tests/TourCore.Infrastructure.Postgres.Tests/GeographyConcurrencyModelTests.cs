using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Geography.Entities;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("EFModel")]
public sealed class GeographyConcurrencyModelTests
{
    [TestMethod]
    public void Geography_revisions_are_optimistic_concurrency_tokens()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);

        AssertRevisionIsConcurrencyToken<Country>(context);
        AssertRevisionIsConcurrencyToken<Region>(context);
        AssertRevisionIsConcurrencyToken<City>(context);
        AssertRevisionIsConcurrencyToken<Resort>(context);
        AssertRevisionIsConcurrencyToken<GeoPointClass>(context);
        AssertRevisionIsConcurrencyToken<GeoPoint>(context);
    }

    [TestMethod]
    public void Geography_revision_migration_is_registered()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);

        Assert.IsTrue(
            context.Database.GetMigrations()
                .Any(migration => migration.EndsWith("_AddGeographyRevisions", StringComparison.Ordinal)));
    }

    private static void AssertRevisionIsConcurrencyToken<TEntity>(TourCoreDbContext context)
    {
        var revision = context.Model.FindEntityType(typeof(TEntity))
            ?.FindProperty("Revision");

        Assert.IsNotNull(revision);
        Assert.IsTrue(revision.IsConcurrencyToken);
    }
}

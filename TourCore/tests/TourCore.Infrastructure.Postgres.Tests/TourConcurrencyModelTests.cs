using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Tours;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("EFModel")]
public sealed class TourConcurrencyModelTests
{
    [TestMethod]
    public void Tour_revision_is_an_optimistic_concurrency_token()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);

        var revision = context.Model.FindEntityType(typeof(Tour))?.FindProperty(nameof(Tour.Revision));

        Assert.IsNotNull(revision);
        Assert.IsTrue(revision.IsConcurrencyToken);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Seating.Entities;
using TourCore.Domain.Transportation.Entities;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("EFModel")]
public sealed class TransportSeatingConcurrencyModelTests
{
    [TestMethod]
    public void Transport_and_seating_revisions_are_concurrency_tokens()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only")
            .Options;
        using var context = new TourCoreDbContext(options);
        AssertToken<Transport>(context);
        AssertToken<VehiclePlan>(context);
        AssertToken<SeatingCell>(context);
    }

    private static void AssertToken<TEntity>(TourCoreDbContext context)
    {
        var property = context.Model.FindEntityType(typeof(TEntity))?.FindProperty("Revision");
        Assert.IsNotNull(property);
        Assert.IsTrue(property.IsConcurrencyToken);
    }
}

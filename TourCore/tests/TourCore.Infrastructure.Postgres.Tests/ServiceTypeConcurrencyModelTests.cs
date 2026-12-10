using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Domain.Services.Entities;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;
[TestClass]
[TestCategory("EFModel")]
public sealed class ServiceTypeConcurrencyModelTests
{
    [TestMethod]
    public void Service_type_revision_is_concurrency_token()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only;Username=model_only").Options;
        using var context = new TourCoreDbContext(options);
        var property = context.Model.FindEntityType(typeof(ServiceType))?.FindProperty("Revision");
        Assert.IsNotNull(property);
        Assert.IsTrue(property.IsConcurrencyToken);
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Services.Excursions;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ExcursionControllerTests
{
    [TestMethod]
    public async Task Controller_rejects_invalid_links_and_incomplete_replacement()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var controller = ActivatorUtilities.CreateInstance<ExcursionsController>(scope.ServiceProvider);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.Create(new CreateExcursionRequest { TransportIds = [1, 1], StartHotelIds = [-1] }));
        Assert.IsTrue(error.Errors.ContainsKey("CityId"));
        Assert.IsTrue(error.Errors.ContainsKey("TransportIds"));
        Assert.IsTrue(error.Errors.ContainsKey("StartHotelIds"));

        var update = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.Update(1, new UpdateExcursionRequest { Name = "Visit", CityId = 1 }));
        Assert.IsTrue(update.Errors.ContainsKey("Revision"));
        Assert.IsTrue(update.Errors.ContainsKey("StartHotelIds"));
        Assert.IsTrue(update.Errors.ContainsKey("TransportIds"));
    }
}

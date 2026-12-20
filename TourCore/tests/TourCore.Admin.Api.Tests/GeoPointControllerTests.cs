using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Geography.GeoPointClasses;
using TourCore.Contracts.Geography.GeoPoints;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class GeoPointControllerTests
{
    [TestMethod]
    public async Task Admin_resolves_geo_handlers_and_validates_requests_before_database_access()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var points = ActivatorUtilities.CreateInstance<GeoPointsController>(scope.ServiceProvider);
        var classes = ActivatorUtilities.CreateInstance<GeoPointClassesController>(scope.ServiceProvider);
        points.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        classes.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            points.Create(new CreateGeoPointRequest { Name = "Port", CityId = 1 }));
        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            classes.Create(new CreateGeoPointClassRequest { Name = new string('A', 256) }));
        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            points.Update(1, new UpdateGeoPointRequest { Name = "Port", ClassId = 1, CityId = 1 }));
        await Assert.ThrowsExactlyAsync<ValidationException>(() => classes.Delete(1, 0));
    }
}

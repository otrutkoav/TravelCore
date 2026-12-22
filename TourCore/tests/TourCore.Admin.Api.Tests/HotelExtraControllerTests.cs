using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class HotelExtraControllerTests
{
    [TestMethod]
    public async Task Controllers_require_a_name_and_complete_offer_updates()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var types = ActivatorUtilities.CreateInstance<HotelExtraTypesController>(scope.ServiceProvider);
        types.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        var offers = ActivatorUtilities.CreateInstance<HotelExtraOffersController>(scope.ServiceProvider);
        offers.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            types.Create(new CreateHotelExtraTypeRequest { Code = new string('A', 51) }));
        Assert.IsTrue(error.Errors.ContainsKey("Name"));
        Assert.IsTrue(error.Errors.ContainsKey("Code"));
        var invalid = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            offers.Update(1, new UpdateHotelExtraOfferRequest()));
        Assert.IsTrue(invalid.Errors.ContainsKey("HotelId"));
        Assert.IsTrue(invalid.Errors.ContainsKey("Revision"));
        Assert.IsTrue(invalid.Errors.ContainsKey("ExtraTypeId"));
        Assert.IsTrue(invalid.Errors.ContainsKey("IsDisabled"));
    }
}

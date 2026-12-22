using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Services.ServiceItems;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ServiceItemControllerTests
{
    [TestMethod]
    public async Task Options_require_revision_and_owner_before_database_access()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var controller = ActivatorUtilities.CreateInstance<ServiceOptionsController>(scope.ServiceProvider);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.SaveParameters(1, new SaveServiceParametersRequest()));
        Assert.IsTrue(error.Errors.ContainsKey("Revision"));
        var invalid = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.Resolve(1, new ResolveVariantRequest()));
        Assert.IsTrue(invalid.Errors.ContainsKey("ServiceTypeId"));
        Assert.IsTrue(invalid.Errors.ContainsKey("Revision"));
        var insurance = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.SaveCoverage(1, 2, new SaveInsuranceCoverageRequest
            {
                Coverage = new InsuranceCoverageDto { Risks = ["Sport", " sport "], InsuredAmount = 100 }
            }));
        Assert.IsTrue(insurance.Errors.ContainsKey("Revision"));
        Assert.IsTrue(insurance.Errors.ContainsKey("Coverage.Program"));
        Assert.IsTrue(insurance.Errors.ContainsKey("Coverage.Territory"));
        Assert.IsTrue(insurance.Errors.ContainsKey("Coverage.Risks"));
        Assert.IsTrue(insurance.Errors.ContainsKey("Coverage.InsuredAmount"));
    }

    [TestMethod]
    public async Task Controller_rejects_missing_class_and_incomplete_schedule()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var controller = ActivatorUtilities.CreateInstance<ServiceItemsController>(scope.ServiceProvider);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.Create(new CreateServiceItemRequest { TimeFrom = new TimeOnly(10, 0) }));
        Assert.IsTrue(error.Errors.ContainsKey("Name"));
        Assert.IsTrue(error.Errors.ContainsKey("ServiceTypeId"));
        Assert.IsTrue(error.Errors.ContainsKey("EndDayOffset"));

        var update = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            controller.Update(1, new UpdateServiceItemRequest { Name = "Visit", ServiceTypeId = 20 }));
        Assert.IsTrue(update.Errors.ContainsKey("Revision"));
        Assert.IsTrue(update.Errors.ContainsKey("IsDisabled"));
    }
}

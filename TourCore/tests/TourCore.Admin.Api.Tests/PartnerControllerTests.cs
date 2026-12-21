using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Partners;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class PartnerControllerTests
{
    [TestMethod]
    public async Task Admin_validates_roles_and_requires_explicit_state_on_update()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var partners = ActivatorUtilities.CreateInstance<PartnersController>(scope.ServiceProvider);
        var groups = ActivatorUtilities.CreateInstance<PartnerGroupsController>(scope.ServiceProvider);
        partners.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        groups.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            partners.Update(2, new UpdatePartnerRequest { Revision = 1, Name = "Existing" }));
        Assert.IsTrue(error.Errors.ContainsKey("RoleCodes"));
        Assert.IsTrue(error.Errors.ContainsKey("IsDisabled"));
        foreach (var roles in new[] { new[] { "Admin" }, new[] { "Supplier", "Supplier" } })
        {
            var invalid = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
                partners.Create(new CreatePartnerRequest { Name = "Partner", RoleCodes = roles }));
            Assert.IsTrue(invalid.Errors.ContainsKey("RoleCodes"));
        }

        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            groups.Update(1, new UpdatePartnerGroupRequest { Name = "Group", Revision = 1 }));
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Services.Visas;
using TourCore.Infrastructure.Postgres;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class VisaControllerTests
{
    [TestMethod]
    public async Task Controllers_validate_document_links_and_deadline_updates_before_writing()
    {
        var configuration = new ConfigurationManager();
        configuration["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only";
        var services = new ServiceCollection();
        services.AddCatalogAndProductApplication();
        services.AddPostgresInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var documents = ActivatorUtilities.CreateInstance<VisaDocumentsController>(scope.ServiceProvider);
        documents.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        var deadlines = ActivatorUtilities.CreateInstance<VisaDeadlinesController>(scope.ServiceProvider);
        deadlines.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

        var error = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            documents.Create(new CreateVisaDocumentRequest { CountryIds = [1, 1] }));
        Assert.IsTrue(error.Errors.ContainsKey("Name"));
        Assert.IsTrue(error.Errors.ContainsKey("CountryIds"));
        var invalid = await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            deadlines.Update(1, new UpdateVisaDeadlineRequest()));
        Assert.IsTrue(invalid.Errors.ContainsKey("ServiceItemId"));
        Assert.IsTrue(invalid.Errors.ContainsKey("Revision"));
        Assert.IsTrue(invalid.Errors.ContainsKey("CityId"));
        Assert.IsTrue(invalid.Errors.ContainsKey("SubmissionDate"));
    }
}

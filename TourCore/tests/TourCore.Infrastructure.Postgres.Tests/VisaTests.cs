using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Handlers;
using TourCore.Application.Services.ServiceItems.Validators;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Handlers;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Application.Services.Visas.Validators;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class VisaTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private UnitOfWork Unit => new(DbContext, new ConcurrencyConflictRegistry());

    private PagedQueryExecutor Executor => new(new EfCoreQuerySpecificationExecutor(DbContext));

    [TestMethod]
    public async Task Country_checklist_is_shared_and_changes_require_current_revision()
    {
        var token = CancellationToken.None;
        var first = new Country("XVA", "XVA", "XVA", "XA", "XVA", 1, DateTime.UtcNow);
        var second = new Country("XVB", "XVB", "XVB", "XB", "XVB", 1, DateTime.UtcNow);
        DbContext.AddRange(first, second);
        await DbContext.SaveChangesAsync();
        var repository = new VisaDocumentRepository(DbContext);
        var writer = new SaveVisaDocumentHandler(repository, Unit, new Clock(), new VisaCommandValidator());
        var reader = new GetVisaDocumentsHandler(repository, Executor);
        var request = new VisaDocumentFields { Name = "Passport", CountryIds = [first.Id, second.Id] };
        var created = await writer.Handle(new CreateVisaDocumentCommand(request), token);
        DbContext.ChangeTracker.Clear();
        var query = new GetVisaDocumentsQuery { Page = 1, PageSize = 20 };
        query.Filter.CountryId = second.Id;
        query.Filter.Search = "pass";
        var row = (await reader.Handle(query, token)).Items.Single();
        Assert.AreEqual(2, row.CountryNames.Length);
        var other = await writer.Handle(new CreateVisaDocumentCommand(
            new VisaDocumentFields { Name = "Passport copy", CountryIds = [second.Id] }), token);
        await CatalogPageAssertions.AssertTwoRowsAsync(query,
            async () => (await reader.Handle(query, token)).Items.Single().Id, created.Id, other.Id, "name");
        query.Filter.Search = "passport";
        request.CountryIds = [first.Id];
        request.IsDisabled = false;
        var edit = new UpdateVisaDocumentCommand(created.Id, created.Revision, request);
        await writer.Handle(edit, token);
        DbContext.ChangeTracker.Clear();
        Assert.AreEqual(other.Id, (await reader.Handle(query, token)).Items.Single().Id);
        var updated = await reader.Handle(new GetVisaDocumentQuery(created.Id), token);
        Assert.AreEqual(first.Id, updated.CountryIds.Single());
        await Assert.ThrowsExactlyAsync<ConflictException>(() => writer.Handle(edit, token));
        request.CountryIds = [int.MaxValue];
        await Assert.ThrowsExactlyAsync<ValidationException>(() => writer.Handle(edit, token));
    }

    [TestMethod]
    public async Task Visa_requires_destination_and_deadlines_are_unique_by_visa_city_and_arrival()
    {
        var token = CancellationToken.None;
        var mode = await DbContext.ServiceTypes.SingleAsync(x => x.Id == (int)ServiceTypeEnum.Visa);
        Assert.AreEqual(ServiceStorageKind.ServiceItems, mode.StorageKind);
        Assert.AreEqual(RoutePointMode.None, mode.RoutePointMode);
        var destination = new Country("XVC", "XVC", "XVC", "XC", "XVC", 1, DateTime.UtcNow);
        var origin = new Country("XVD", "XVD", "XVD", "XD", "XVD", 1, DateTime.UtcNow);
        DbContext.AddRange(destination, origin);
        await DbContext.SaveChangesAsync();
        var city = new City(origin.Id, "Office", "Office", "XVC", 1, false, DateTime.UtcNow);
        DbContext.Add(city);
        await DbContext.SaveChangesAsync();
        var items = new ServiceItemRepository(DbContext);
        var cities = new CityRepository(DbContext);
        var writer = new SaveServiceItemHandler(items, Unit, new Clock(), new ServiceOptionsRepository(DbContext),
            cities, new CountryRepository(DbContext), new ServiceItemCommandValidator());
        var visa = new CreateServiceItemCommand { ServiceTypeId = mode.Id, Name = "Visitor" };
        await Assert.ThrowsExactlyAsync<ValidationException>(() => writer.Handle(visa, token));
        visa.CountryId = destination.Id;
        var item = await writer.Handle(visa, token);
        Assert.AreEqual(1, await DbContext.ServiceVariants.CountAsync(x => x.ServiceItemId == item.Id));
        DbContext.ChangeTracker.Clear();

        var repository = new VisaDeadlineRepository(DbContext);
        var deadlines = new SaveVisaDeadlineHandler(repository, items, cities, Unit, new Clock(), new VisaCommandValidator());
        var reader = new GetVisaDeadlinesHandler(repository, Executor);
        var request = new VisaDeadlineFields
        {
            ServiceItemId = item.Id,
            CityId = city.Id,
            ArrivalDate = new DateOnly(2028, 3, 10),
            SubmissionDate = new DateOnly(2028, 3, 11)
        };
        var create = new CreateVisaDeadlineCommand(request);
        await Assert.ThrowsExactlyAsync<ValidationException>(() => deadlines.Handle(create, token));
        request.SubmissionDate = request.ArrivalDate.AddDays(-7);
        var created = await deadlines.Handle(create, token);
        DbContext.ChangeTracker.Clear();
        var move = new UpdateServiceItemCommand
        {
            Id = item.Id,
            ServiceTypeId = mode.Id,
            Name = item.Name,
            ExpectedRevision = item.Revision,
            CountryId = origin.Id,
            IsDisabled = false
        };
        var blocked = await Assert.ThrowsExactlyAsync<ConflictException>(() => writer.Handle(move, token));
        Assert.AreEqual(ErrorCode.VisaCountryInUse, blocked.Code);
        var page = new GetVisaDeadlinesQuery { Page = 1, PageSize = 20, SortBy = "cityId" };
        page.Filter.ServiceItemId = item.Id;
        var another = await deadlines.Handle(new CreateVisaDeadlineCommand(new VisaDeadlineFields
        {
            ServiceItemId = item.Id,
            CityId = city.Id,
            ArrivalDate = request.ArrivalDate.AddDays(1),
            SubmissionDate = request.SubmissionDate
        }), token);
        await CatalogPageAssertions.AssertTwoRowsAsync(page,
            async () => (await reader.Handle(page, token)).Items.Single().Id, created.Id, another.Id, "arrivalDate");
        page.Filter.ArrivalDate = request.ArrivalDate;
        Assert.AreEqual(city.Name, (await reader.Handle(page, token)).Items.Single().CityName);
        request.IsDisabled = true;
        var edit = new UpdateVisaDeadlineCommand(created.Id, created.Revision, request);
        await deadlines.Handle(edit, token);
        DbContext.ChangeTracker.Clear();
        page.Filter.IsDisabled = false;
        Assert.AreEqual(0, (await reader.Handle(page, token)).TotalCount);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => deadlines.Handle(edit, token));
        var error = await Assert.ThrowsExactlyAsync<ConflictException>(() => deadlines.Handle(create, token));
        Assert.AreEqual(ErrorCode.VisaDeadlineExists, error.Code);
    }
}

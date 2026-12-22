using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Handlers;
using TourCore.Application.Services.ServiceItems.Queries;
using TourCore.Application.Services.ServiceItems.Validators;
using TourCore.Domain.Geography.Entities;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

using TourCore.Domain.Services.Entities;
using TourCore.Infrastructure.Postgres.Persistence.Repositories.Services;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class ServiceItemTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private SaveServiceItemHandler Writer => new(
        new ServiceItemRepository(DbContext),
        new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()),
        new Clock(),
        new ServiceOptionsRepository(DbContext),
        new CityRepository(DbContext),
        new CountryRepository(DbContext),
        new ServiceItemCommandValidator());

    private GetServiceItemsHandler Reader => new(
        new ServiceItemRepository(DbContext),
        new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));

    [TestMethod]
    public async Task Country_filter_includes_city_and_direct_country_with_stable_paging()
    {
        var token = CancellationToken.None;
        var type = new ServiceType("Visit", DateTime.UtcNow);
        var country = new Country("XPP", "XPP", "XPP", "XP", "XPP", 1, DateTime.UtcNow);
        DbContext.AddRange(type, country);
        await DbContext.SaveChangesAsync();
        var city = new City(country.Id, "City", "City", "XPC", 1, false, DateTime.UtcNow);
        DbContext.Add(city);
        await DbContext.SaveChangesAsync();
        var command = new CreateServiceItemCommand
        {
            Name = "Visit",
            ServiceTypeId = type.Id,
            CountryId = country.Id,
            CityId = city.Id,
            TimeFrom = new TimeOnly(23, 30),
            TimeTo = new TimeOnly(1, 0),
            EndDayOffset = 1
        };
        var first = await Writer.Handle(command, token);
        command.CityId = null;
        var second = await Writer.Handle(command, token);
        command.CountryId = null;
        await Writer.Handle(command, token);
        DbContext.ChangeTracker.Clear();
        var stored = await DbContext.ServiceItems.Include(x => x.Variants).SingleAsync(x => x.Id == first.Id);
        Assert.IsNull(stored.CountryId);
        Assert.AreEqual(1, stored.Variants.Count);
        Assert.AreEqual(new TimeOnly(23, 30), stored.TimeFrom);
        var query = new GetServiceItemsQuery
        {
            Filter = { ServiceTypeId = type.Id, CountryId = country.Id },
            SortBy = "countryId",
            PageSize = 1
        };
        var page = await Reader.Handle(query, token);
        Assert.AreEqual(2, page.TotalCount);
        Assert.AreEqual(first.Id, page.Items.Single().Id);
        Assert.AreEqual("XPP", page.Items.Single().CountryName);
        query.Page = 2;
        Assert.AreEqual(second.Id, (await Reader.Handle(query, token)).Items.Single().Id);
        await CatalogPageAssertions.AssertTwoRowsAsync(query,
            async () => (await Reader.Handle(query, token)).Items.Single().Id, first.Id, second.Id, "name");
        command.CityId = city.Id;
        command.CountryId = country.Id + 1;
        await Assert.ThrowsExactlyAsync<ValidationException>(() => Writer.Handle(command, token));
    }

    [TestMethod]
    public async Task Code_is_unique_per_class_and_archive_keeps_variant_and_revision()
    {
        var token = CancellationToken.None;
        var type = new ServiceType("Visit", DateTime.UtcNow);
        var other = new ServiceType("Entry", DateTime.UtcNow);
        DbContext.AddRange(type, other);
        await DbContext.SaveChangesAsync();
        var command = new CreateServiceItemCommand { ServiceTypeId = type.Id, Name = "Visit", Code = " vip " };
        var item = await Writer.Handle(command, token);
        Assert.AreEqual("VIP", item.Code);
        var update = new UpdateServiceItemCommand
        {
            ServiceTypeId = other.Id,
            Id = item.Id,
            Name = item.Name,
            Code = item.Code,
            ExpectedRevision = item.Revision,
            IsDisabled = true
        };
        await Assert.ThrowsExactlyAsync<ValidationException>(() => Writer.Handle(update, token));
        update.ServiceTypeId = type.Id;
        var archived = await Writer.Handle(update, token);
        Assert.IsTrue(archived.IsDisabled);
        Assert.AreEqual(item.Revision + 1, archived.Revision);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => Writer.Handle(update, token));
        Assert.AreEqual(1, await DbContext.ServiceVariants.CountAsync(x => x.ServiceItemId == item.Id));
        command.ServiceTypeId = other.Id;
        await Writer.Handle(command, token);
        command.Code = "VIP";
        command.ServiceTypeId = type.Id;
        var duplicate = await Assert.ThrowsExactlyAsync<ConflictException>(() => Writer.Handle(command, token));
        Assert.AreEqual(ErrorCode.ServiceItemCodeExists, duplicate.Code);
    }

    [TestMethod]
    public async Task Specialized_and_pending_types_cannot_own_service_items()
    {
        foreach (var id in new[] { 1, 7 })
        {
            var command = new CreateServiceItemCommand { ServiceTypeId = id, Name = "Visit" };
            await Assert.ThrowsExactlyAsync<ValidationException>(() => Writer.Handle(command, CancellationToken.None));
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.Excursions.Commands;
using TourCore.Application.Services.Excursions.Handlers;
using TourCore.Application.Services.Excursions.Queries;
using TourCore.Application.Services.Excursions.Validators;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Domain.Transportation.Entities;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class ExcursionTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private SaveExcursionHandler Writer => new(
        new ExcursionRepository(DbContext),
        new CityRepository(DbContext),
        new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()),
        new Clock(),
        new ExcursionCommandValidator());

    private GetExcursionsHandler Reader => new(
        new ExcursionRepository(DbContext),
        new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));

    [TestMethod]
    public async Task Only_excursion_class_is_enabled_by_migration()
    {
        var modes = await DbContext.ServiceTypes.Where(x => x.Id == 4 || x.Id == 7 || x.Id == 9)
            .ToDictionaryAsync(x => x.Id);
        Assert.AreEqual(ServiceStorageKind.Specialized, modes[4].StorageKind);
        Assert.AreEqual(RoutePointMode.None, modes[4].RoutePointMode);
        Assert.AreEqual(ServiceStorageKind.Pending, modes[7].StorageKind);
        Assert.AreEqual(ServiceStorageKind.Pending, modes[9].StorageKind);
    }

    [TestMethod]
    public async Task Links_filter_before_paging_and_replace_atomically()
    {
        var token = CancellationToken.None;
        var now = DateTime.UtcNow;
        var country = new Country("XEX", "XEX", "XEX", "XE", "XEX", 1, now);
        var bus = new Transport("Bus", now);
        DbContext.AddRange(country, bus);
        await DbContext.SaveChangesAsync();
        var city = new City(country.Id, "City", "City", "XEX", 1, false, now);
        DbContext.Add(city);
        await DbContext.SaveChangesAsync();
        var hotel = new Hotel(country.Id, city.Id, "Hotel", "5", now, code: "EXH");
        DbContext.Add(hotel);
        await DbContext.SaveChangesAsync();
        var create = new CreateExcursionCommand
        {
            Name = "Museum",
            Code = " ex ",
            CityId = city.Id,
            TransportIds = [bus.Id],
            StartHotelIds = [hotel.Id],
            TimeFrom = new TimeOnly(23, 0),
            TimeTo = new TimeOnly(1, 30),
            EndDayOffset = 1
        };
        var first = await Writer.Handle(create, token);
        Assert.AreEqual("EX", first.Code);
        Assert.IsFalse(first.AllowsWithoutTransport);
        create.Code = null;
        var second = await Writer.Handle(create, token);
        create.StartHotelIds = [];
        await Writer.Handle(create, token);
        DbContext.ChangeTracker.Clear();
        var query = new GetExcursionsQuery
        {
            Filter = { Search = "museum", CountryId = country.Id, CityId = city.Id,
                StartHotelId = hotel.Id, TransportId = bus.Id, AllowsWithoutTransport = false, IsDisabled = false },
            SortBy = "cityId",
            PageSize = 1,
            Page = 2
        };
        var result = await Reader.Handle(query, token);
        Assert.AreEqual(2, result.TotalCount);
        Assert.AreEqual(second.Id, result.Items.Single().Id);
        await CatalogPageAssertions.AssertTwoRowsAsync(query,
            async () => (await Reader.Handle(query, token)).Items.Single().Id, first.Id, second.Id, "name");
        var item = await Reader.Handle(new GetExcursionByIdQuery(first.Id), token);
        Assert.AreEqual(hotel.Id, item.StartHotelIds.Single());
        Assert.AreEqual(bus.Id, item.TransportIds.Single());
        var update = new UpdateExcursionCommand
        {
            Id = item.Id,
            Name = item.Name,
            CityId = city.Id,
            Code = item.Code,
            ExpectedRevision = item.Revision,
            IsDisabled = true,
            AllowsWithoutTransport = true,
            StartHotelIds = [],
            TransportIds = []
        };
        var changed = await Writer.Handle(update, token);
        Assert.AreEqual(2L, changed.Revision);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => Writer.Handle(update, token));
        DbContext.ChangeTracker.Clear();
        var saved = await Reader.Handle(new GetExcursionByIdQuery(item.Id), token);
        Assert.IsTrue(saved.IsDisabled);
        Assert.AreEqual(0, saved.StartHotelIds.Length);
        Assert.AreEqual(0, saved.TransportIds.Length);
        create.CountryId = country.Id + 1;
        await Assert.ThrowsExactlyAsync<ValidationException>(() => Writer.Handle(create, token));
        create.CountryId = country.Id;
        create.StartHotelIds = [int.MaxValue];
        var missing = await Assert.ThrowsExactlyAsync<NotFoundException>(() => Writer.Handle(create, token));
        Assert.AreEqual(ErrorCode.HotelNotFound, missing.Code);
        create.StartHotelIds = [];
        create.Code = "EX";
        var duplicate = await Assert.ThrowsExactlyAsync<ConflictException>(() => Writer.Handle(create, token));
        Assert.AreEqual(ErrorCode.ExcursionCodeExists, duplicate.Code);
    }
}

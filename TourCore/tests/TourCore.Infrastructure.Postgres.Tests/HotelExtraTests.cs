using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Application.Services.HotelExtras.Handlers;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Application.Services.HotelExtras.Validators;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;
using TourCore.Infrastructure.Postgres.Persistence.Repositories.Hotels;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class HotelExtraTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private UnitOfWork Unit => new(DbContext, new ConcurrencyConflictRegistry());

    private SaveHotelExtraTypeHandler Types => new(
        new HotelExtraTypeRepository(DbContext), Unit, new Clock(), new HotelExtraValidator());

    private SaveHotelExtraOfferHandler Offers => new(
        new HotelExtraOfferRepository(DbContext), new HotelRepository(DbContext),
        new HotelExtraTypeRepository(DbContext), Unit, new Clock(), new HotelExtraValidator());

    private GetHotelExtraOffersHandler Reader => new(
        new HotelExtraOfferRepository(DbContext),
        new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));

    [TestMethod]
    public async Task Extra_type_is_specialized_and_normalized_codes_stay_unique()
    {
        var token = CancellationToken.None;
        var mode = await DbContext.ServiceTypes.SingleAsync(x => x.Id == (int)ServiceTypeEnum.AddHotel);
        Assert.AreEqual(ServiceStorageKind.Specialized, mode.StorageKind);
        Assert.AreEqual(RoutePointMode.None, mode.RoutePointMode);
        var request = new HotelExtraTypeFields { Name = "Green tax", Code = " eco " };
        var create = new CreateHotelExtraTypeCommand(request);
        var type = await Types.Handle(create, token);
        Assert.AreEqual("ECO", type.Code);
        var reader = new GetHotelExtraTypesHandler(new HotelExtraTypeRepository(DbContext),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));
        var query = new GetHotelExtraTypesQuery { Page = 1, PageSize = 20, SortBy = "name" };
        query.Filter.Search = "green";
        Assert.AreEqual(type.Id, (await reader.Handle(query, token)).Items.Single().Id);
        var another = await Types.Handle(new CreateHotelExtraTypeCommand(
            new HotelExtraTypeFields { Name = "Green fee" }), token);
        await CatalogPageAssertions.AssertTwoRowsAsync(query,
            async () => (await reader.Handle(query, token)).Items.Single().Id, type.Id, another.Id, "name");
        request.Code = "ECO";
        var conflict = await Assert.ThrowsExactlyAsync<ConflictException>(() => Types.Handle(create, token));
        Assert.AreEqual(ErrorCode.HotelExtraTypeCodeExists, conflict.Code);
    }

    [TestMethod]
    public async Task Shared_type_controls_availability_but_preserves_each_hotels_own_offer()
    {
        var token = CancellationToken.None;
        var now = DateTime.UtcNow;
        var country = new Country("XHE", "XHE", "XHE", "XE", "XHE", 1, now);
        DbContext.Add(country);
        await DbContext.SaveChangesAsync();
        var city = new City(country.Id, "City", "City", "XHE", 1, false, now);
        DbContext.Add(city);
        await DbContext.SaveChangesAsync();
        var first = new Hotel(country.Id, city.Id, "Alpha", "5", now, code: "XHA");
        var second = new Hotel(country.Id, city.Id, "Beta", "4", now, code: "XHB");
        DbContext.AddRange(first, second);
        await DbContext.SaveChangesAsync();
        var typeRequest = new HotelExtraTypeFields { Name = "Dinner" };
        var type = await Types.Handle(new CreateHotelExtraTypeCommand(typeRequest), token);
        var request = new HotelExtraOfferFields
        {
            HotelId = first.Id,
            ExtraTypeId = type.Id,
            Description = " New Year "
        };
        var create = new CreateHotelExtraOfferCommand(request);
        var offer = await Offers.Handle(create, token);
        request.HotelId = second.Id;
        var other = await Offers.Handle(create, token);
        DbContext.ChangeTracker.Clear();
        var page = new GetHotelExtraOffersQuery { Page = 2, PageSize = 1, SortBy = "extraTypeId" };
        page.Filter.CountryId = country.Id;
        page.Filter.CityId = city.Id;
        page.Filter.ExtraTypeId = type.Id;
        page.Filter.Search = "dinner";
        page.Filter.IsAvailable = true;
        var results = await Reader.Handle(page, token);
        Assert.AreEqual(2, results.TotalCount);
        Assert.AreEqual(other.Id, results.Items.Single().Id);
        await CatalogPageAssertions.AssertTwoRowsAsync(page,
            async () => (await Reader.Handle(page, token)).Items.Single().Id, offer.Id, other.Id, "hotelId");
        request.IsDisabled = true;
        var edit = new UpdateHotelExtraOfferCommand(offer.Id, offer.Revision, request);
        var moved = await Assert.ThrowsExactlyAsync<ConflictException>(() => Offers.Handle(edit, token));
        Assert.AreEqual(ErrorCode.HotelExtraOfferIdentity, moved.Code);
        request.HotelId = first.Id;
        await Offers.Handle(edit, token);
        DbContext.ChangeTracker.Clear();
        await Assert.ThrowsExactlyAsync<ConflictException>(() => Offers.Handle(edit, token));
        typeRequest.IsDisabled = true;
        var update = new UpdateHotelExtraTypeCommand(type.Id, type.Revision, typeRequest);
        var archived = await Types.Handle(update, token);
        DbContext.ChangeTracker.Clear();
        page.Page = 1;
        Assert.AreEqual(0, (await Reader.Handle(page, token)).TotalCount);
        var blocked = await Assert.ThrowsExactlyAsync<ConflictException>(() => Offers.Handle(create, token));
        Assert.AreEqual(ErrorCode.HotelExtraTypeDisabled, blocked.Code);
        typeRequest.IsDisabled = false;
        update = update with
        {
            ExpectedRevision = archived.Revision
        };
        await Types.Handle(update, token);
        DbContext.ChangeTracker.Clear();
        Assert.AreEqual(other.Id, (await Reader.Handle(page, token)).Items.Single().Id);
        page.Filter.HotelId = first.Id;
        page.Filter.IsAvailable = false;
        Assert.AreEqual("New Year", (await Reader.Handle(page, token)).Items.Single().Description);
        var duplicate = await Assert.ThrowsExactlyAsync<ConflictException>(() => Offers.Handle(create, token));
        Assert.AreEqual(ErrorCode.HotelExtraOfferExists, duplicate.Code);
    }
}

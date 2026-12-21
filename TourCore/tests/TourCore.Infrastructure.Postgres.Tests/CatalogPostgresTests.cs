using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.GeoPoints.Handlers;
using TourCore.Application.Geography.GeoPoints.Queries;
using TourCore.Application.Geography.Regions.Handlers;
using TourCore.Application.Geography.Regions.Queries;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Domain.Partners.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class CatalogPostgresTests : PostgresIntegrationTestBase
{
    [TestMethod]
    public async Task Geo_points_use_city_country_and_filter_before_stable_paging()
    {
        var country = await AddCountryAsync("XAA");
        var now = DateTime.UtcNow;
        var city = new City(country.Id, "City", "City", "XXX", 1, false, now);
        var station = new GeoPointClass("Station", now);
        var port = new GeoPointClass("Port", now);
        DbContext.AddRange(city, station, port);
        await DbContext.SaveChangesAsync();
        var first = new GeoPoint(station.Id, city.Id, "North", now, "Match");
        var second = new GeoPoint(station.Id, city.Id, "Match south", now);
        DbContext.AddRange(first, second, new GeoPoint(port.Id, city.Id, "Match south", now));
        await DbContext.SaveChangesAsync();

        var handler = new GetGeoPointsHandler(
            new GeoPointRepository(DbContext),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));
        var query = new GetGeoPointsQuery
        {
            Filter = { CityId = city.Id, ClassId = station.Id, CountryId = country.Id, Search = " Match " },
            SortBy = "classId",
            PageSize = 1,
            Page = 2
        };
        var page = await handler.Handle(query, CancellationToken.None);
        Assert.AreEqual(2, page.TotalCount);
        var row = page.Items.Single();
        Assert.AreEqual(Math.Max(first.Id, second.Id), row.Id);
        Assert.AreEqual(("Station", "City", country.Id), (row.ClassName, row.CityName, row.CountryId));
        query.Filter.CountryId = -1;
        Assert.AreEqual(0, (await handler.Handle(query, CancellationToken.None)).TotalCount);

        await using var other = await OpenSecondContextAsync();
        var stale = await other.GeoPoints.SingleAsync(x => x.Id == first.Id);
        first.Update(station.Id, city.Id, "New name", now);
        await DbContext.SaveChangesAsync();
        other.GeoPoints.Remove(stale);
        await AssertConflictAsync(other, ErrorCode.GeoPointRevisionConflict);
    }

    [TestMethod]
    public async Task Geo_point_class_rejects_duplicate_and_referenced_delete()
    {
        var country = await AddCountryAsync("XAA");
        var now = DateTime.UtcNow;
        var city = new City(country.Id, "City", "City", "XXX", 1, false, now);
        var station = new GeoPointClass("Station", now);
        DbContext.AddRange(city, station);
        await DbContext.SaveChangesAsync();
        DbContext.Add(new GeoPoint(station.Id, city.Id, "Central", now));
        await DbContext.SaveChangesAsync();
        await using var duplicate = await OpenSecondContextAsync();
        duplicate.Add(new GeoPointClass(station.Name, now));
        await AssertConflictAsync(duplicate, ErrorCode.GeoPointClassNameExists);
        await using var other = await OpenSecondContextAsync();
        other.Remove(await other.GeoPointClasses.SingleAsync(x => x.Id == station.Id));
        await AssertConflictAsync(other, ErrorCode.GeoPointClassInUse);
    }

    [TestMethod]
    [DataRow(SortDirection.Asc)]
    [DataRow(SortDirection.Desc)]
    public async Task Regions_filter_before_paging_and_break_ties_by_id(SortDirection direction)
    {
        var country = await AddCountryAsync("XAA");
        var other = await AddCountryAsync("YBB");
        var now = DateTime.UtcNow;
        var low = new Region(country.Id, "Match low", "L", now, sortOrder: 1);
        var first = new Region(country.Id, "Match first", "A", now, sortOrder: 2);
        var second = new Region(country.Id, "Second", "B", now, "Match alternate", 2);
        var high = new Region(country.Id, "Match high", "H", now, sortOrder: 3);
        DbContext.Regions.AddRange(
            high, first, low, second,
            new Region(other.Id, "Match foreign", "F", now),
            new Region(country.Id, "Outside", "O", now));
        await DbContext.SaveChangesAsync();

        var commands = new List<string>();
        await using var reader = await OpenSecondContextAsync(commands);
        var handler = new GetRegionsHandler(
            new RegionRepository(reader),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(reader)));
        var query = new GetRegionsQuery
        {
            Filter = { CountryId = country.Id, Search = " Match " },
            SortBy = "sortOrder",
            SortDirection = direction,
            PageSize = 2
        };
        var pageOne = await handler.Handle(query, CancellationToken.None);
        query.Page = 2;
        var pageTwo = await handler.Handle(query, CancellationToken.None);
        query.Page = 3;
        var empty = await handler.Handle(query, CancellationToken.None);

        var ascending = direction == SortDirection.Asc;
        Assert.AreEqual(4, pageOne.TotalCount);
        Assert.AreEqual(4, pageTwo.TotalCount);
        Assert.AreEqual(4, empty.TotalCount);
        CollectionAssert.AreEqual(
            new[] { ascending ? low.Id : high.Id, first.Id },
            pageOne.Items.Select(item => item.Id).ToArray());
        CollectionAssert.AreEqual(
            new[] { second.Id, ascending ? high.Id : low.Id },
            pageTwo.Items.Select(item => item.Id).ToArray());
        Assert.IsEmpty(empty.Items);

        // A coincidentally ordered heap must not hide a missing tie-breaker.
        var pages = commands.Where(sql => sql.Contains("LIMIT") && sql.Contains("OFFSET")).ToArray();
        Assert.IsNotEmpty(pages);
        foreach (var sql in pages)
        {
            StringAssert.Contains(sql, "WHERE");
            StringAssert.Matches(sql, new(@"ORDER BY [^\r\n]*""SortOrder""(?: DESC)?, \w+\.""Id"""));
        }
    }

    [TestMethod]
    public async Task Stale_region_update_preserves_the_saved_revision()
    {
        var country = await AddCountryAsync("XAA");
        var region = new Region(country.Id, "Original", "A", DateTime.UtcNow);
        DbContext.Regions.Add(region);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await other.Regions.SingleAsync(item => item.Id == region.Id);

        region.Update(country.Id, "Saved", region.Code, DateTime.UtcNow);
        await DbContext.SaveChangesAsync();
        stale.Update(country.Id, "Stale", stale.Code, DateTime.UtcNow);
        await AssertConflictAsync(other, ErrorCode.RegionRevisionConflict);

        var saved = await DbContext.Regions.AsNoTracking().SingleAsync(item => item.Id == region.Id);
        Assert.AreEqual("Saved", saved.Name);
        Assert.AreEqual(2L, saved.Revision);
    }

    [TestMethod]
    public async Task Stale_hotel_update_cannot_overwrite_a_newer_name()
    {
        var country = await AddCountryAsync("XAA");
        var city = new City(country.Id, "City", "City", "XXX", 1, false, DateTime.UtcNow);
        DbContext.Cities.Add(city);
        await DbContext.SaveChangesAsync();
        var hotel = new Hotel(country.Id, city.Id, "Original", "3", DateTime.UtcNow, code: "HX");
        DbContext.Hotels.Add(hotel);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await other.Hotels.SingleAsync(item => item.Id == hotel.Id);

        hotel.Update(country.Id, city.Id, "Saved", "4", DateTime.UtcNow, code: hotel.Code);
        await DbContext.SaveChangesAsync();
        stale.Update(country.Id, city.Id, "Stale", "5", DateTime.UtcNow, code: stale.Code);
        await AssertConflictAsync(other, ErrorCode.HotelRevisionConflict);

        var saved = await DbContext.Hotels.AsNoTracking().SingleAsync(item => item.Id == hotel.Id);
        Assert.AreEqual("Saved", saved.Name);
        Assert.AreEqual(2L, saved.Revision);
    }

    [TestMethod]
    public async Task Stale_delete_cannot_remove_an_updated_hotel_category()
    {
        var category = new HotelCategory("Original", DateTime.UtcNow);
        DbContext.HotelCategories.Add(category);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await other.HotelCategories.SingleAsync(item => item.Id == category.Id);

        category.Update("Saved", DateTime.UtcNow);
        await DbContext.SaveChangesAsync();
        other.HotelCategories.Remove(stale);
        await AssertConflictAsync(other, ErrorCode.HotelCategoryRevisionConflict);

        var saved = await DbContext.HotelCategories.AsNoTracking().SingleAsync(item => item.Id == category.Id);
        Assert.AreEqual("Saved", saved.Name);
        Assert.AreEqual(2L, saved.Revision);
    }

    [TestMethod]
    public async Task Role_only_update_rejects_concurrent_partner_rename()
    {
        var details = new PartnerDetails("Company", null, null, null, null, null, false, ["Agent"]);
        var partner = new Partner(details, DateTime.UtcNow);
        DbContext.Partners.Add(partner);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await new PartnerRepository(other).GetByIdAsync(partner.Id, CancellationToken.None);

        partner.Update(details with { RoleCodes = ["Agent", "Supplier"] }, DateTime.UtcNow);
        await DbContext.SaveChangesAsync();
        stale.Update(details with { Name = "Renamed" }, DateTime.UtcNow);
        await AssertConflictAsync(other, ErrorCode.PartnerRevisionConflict);

        Assert.AreEqual(2, await DbContext.PartnerRoles.CountAsync(role => role.PartnerId == partner.Id));
    }

    [TestMethod]
    public async Task Service_item_archive_rejects_concurrent_rename()
    {
        var type = new ServiceType("Visit", DateTime.UtcNow);
        DbContext.Add(type);
        await DbContext.SaveChangesAsync();
        var details = new ServiceItemDetails("Visit", null, null, null, null, null, null, null, false);
        var item = new ServiceItem(type.Id, details, null, DateTime.UtcNow);
        DbContext.Add(item);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await new ServiceItemRepository(other).GetByIdAsync(item.Id, CancellationToken.None);
        item.Update(details with { IsDisabled = true }, null, DateTime.UtcNow);
        await DbContext.SaveChangesAsync();
        stale.Update(details with { Name = "Renamed" }, null, DateTime.UtcNow);
        await AssertConflictAsync(other, ErrorCode.ServiceItemRevisionConflict);
    }

    [TestMethod]
    public async Task Changes_to_excursion_transport_reject_concurrent_rename()
    {
        var country = await AddCountryAsync("XEX");
        var now = DateTime.UtcNow;
        var city = new City(country.Id, "City", "City", "XEX", 1, false, now);
        var transport = new Domain.Transportation.Entities.Transport("Bus", now);
        DbContext.AddRange(city, transport);
        await DbContext.SaveChangesAsync();
        var details = new ExcursionDetails("Visit", null, null, city.Id, null, null, null,
            null, null, null, true, [], [], false);
        var item = new Excursion(details, now);
        DbContext.Add(item);
        await DbContext.SaveChangesAsync();
        await using var other = await OpenSecondContextAsync();
        var stale = await new ExcursionRepository(other).GetByIdAsync(item.Id, CancellationToken.None);
        item.Update(details with { TransportIds = [transport.Id] }, DateTime.UtcNow);
        await DbContext.SaveChangesAsync();
        stale.Update(details with { Name = "Renamed" }, DateTime.UtcNow);
        await AssertConflictAsync(other, ErrorCode.ExcursionRevisionConflict);
    }

    private async Task<Country> AddCountryAsync(string code)
    {
        var country = new Country(code, code, code, code[..2], code, 1, DateTime.UtcNow);
        DbContext.Countries.Add(country);
        await DbContext.SaveChangesAsync();
        return country;
    }

    private async Task<TourCoreDbContext> OpenSecondContextAsync(List<string>? commands = null)
    {
        // Independent change trackers share the test's rollback boundary.
        var builder = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql(DbContext.Database.GetDbConnection());
        if (commands is not null)
            builder.LogTo(commands.Add, [RelationalEventId.CommandExecuted]);
        var other = new TourCoreDbContext(builder.Options);
        await other.Database.UseTransactionAsync(DbContext.Database.CurrentTransaction!.GetDbTransaction());
        return other;
    }

    private static async Task AssertConflictAsync(TourCoreDbContext other, string code)
    {
        var unit = new UnitOfWork(other, new ConcurrencyConflictRegistry());
        var error = await Assert.ThrowsExactlyAsync<ConflictException>(() =>
            unit.SaveChangesAsync(CancellationToken.None));
        Assert.AreEqual(code, error.Code);
    }
}

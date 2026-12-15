using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.Regions.Handlers;
using TourCore.Application.Geography.Regions.Queries;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Hotels.Entities;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class CatalogPostgresTests : PostgresIntegrationTestBase
{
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

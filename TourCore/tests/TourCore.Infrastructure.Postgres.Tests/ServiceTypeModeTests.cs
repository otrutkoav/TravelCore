using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceTypes.Commands;
using TourCore.Application.Services.ServiceTypes.Handlers;
using TourCore.Application.Services.ServiceTypes.Queries;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Migrations;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories.Services;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class ServiceTypeModeTests : PostgresIntegrationTestBase
{
    [TestMethod]
    public async Task Migration_preserves_legacy_routing_and_only_reserves_seeded_ids()
    {
        // The temporary table shadows the real catalog only in this test transaction.
        await DbContext.Database.ExecuteSqlRawAsync("""
            CREATE TEMP TABLE "ServiceTypes" ("Id" integer PRIMARY KEY, "IsRoute" boolean NOT NULL) ON COMMIT DROP;
            INSERT INTO "ServiceTypes" VALUES (1,true),(2,true),(7,true),(11,true),(16,false);
            """);
        var migration = new AddServiceTypeModes();
        var generator = DbContext.GetService<IMigrationsSqlGenerator>();
        foreach (var command in generator.Generate(migration.UpOperations))
            await DbContext.Database.ExecuteSqlRawAsync(command.CommandText);

        var modes = await DbContext.ServiceTypes
            .Select(x => new { x.Id, x.RoutePointMode, x.IsSystem, x.StorageKind })
            .ToDictionaryAsync(x => x.Id);

        Assert.AreEqual(RoutePointMode.Automatic, modes[1].RoutePointMode);
        Assert.AreEqual(RoutePointMode.Explicit, modes[2].RoutePointMode);
        Assert.AreEqual(RoutePointMode.Pending, modes[7].RoutePointMode);
        Assert.IsTrue(modes[7].IsSystem);
        Assert.IsFalse(modes[11].IsSystem);
        Assert.AreEqual(ServiceStorageKind.ServiceItems, modes[11].StorageKind);
        Assert.AreEqual(RoutePointMode.Explicit, modes[11].RoutePointMode);
        Assert.AreEqual(RoutePointMode.None, modes[16].RoutePointMode);

        foreach (var command in generator.Generate(migration.DownOperations))
            await DbContext.Database.ExecuteSqlRawAsync(command.CommandText);

        var restored = await DbContext.Database.SqlQueryRaw<int>(
            """SELECT "Id" FROM "ServiceTypes" WHERE "IsRoute" ORDER BY "Id" """).ToArrayAsync();
        CollectionAssert.AreEqual(new[] { 1, 2, 7, 11 }, restored);
    }

    [TestMethod]
    public async Task System_class_allows_rename_and_rejects_removal()
    {
        var hotel = await DbContext.ServiceTypes.SingleAsync(x => x.Id == 3);
        Assert.IsTrue(hotel.IsSystem);
        Assert.IsFalse(hotel.AllowsSettings(hotel.Code, hotel.IsDuration, false));
        var revision = hotel.Revision;
        hotel.Update("Renamed", DateTime.UtcNow, hotel.Code, hotel.NameEn, hotel.IsDuration, hotel.IsRoute);
        await DbContext.SaveChangesAsync();
        Assert.AreEqual(revision + 1, hotel.Revision);
        Assert.AreEqual(RoutePointMode.Automatic, hotel.RoutePointMode);

        var handler = new DeleteServiceTypeHandler(
            new ServiceTypeRepository(DbContext),
            new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()));
        var error = await Assert.ThrowsExactlyAsync<ConflictException>(() =>
            handler.Handle(new DeleteServiceTypeCommand(hotel.Id), CancellationToken.None));
        Assert.AreEqual(ErrorCode.ServiceTypeProtected, error.Code);
    }

    [TestMethod]
    public async Task Custom_classes_filter_and_sort_by_mode_before_paging()
    {
        var first = new ServiceType("First", DateTime.UtcNow, isRoute: true);
        var second = new ServiceType("Second", DateTime.UtcNow, isRoute: true);
        DbContext.AddRange(first, second, new ServiceType("Simple", DateTime.UtcNow));
        await DbContext.SaveChangesAsync();

        var handler = new GetServiceTypesHandler(
            new ServiceTypeRepository(DbContext),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));
        var query = new GetServiceTypesQuery
        {
            Page = 2,
            PageSize = 1,
            SortBy = "routePointMode",
            Filter = { IsSystem = false, IsRoute = true }
        };
        var result = await handler.Handle(query, CancellationToken.None);
        Assert.AreEqual(2, result.TotalCount);
        Assert.AreEqual(Math.Max(first.Id, second.Id), result.Items.Single().Id);
        Assert.IsTrue(result.Items.Single().IsRoute);
    }
}

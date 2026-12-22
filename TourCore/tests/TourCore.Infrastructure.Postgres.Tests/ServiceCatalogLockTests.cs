using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class ServiceCatalogLockTests : PostgresIntegrationTestBase
{
    private TourCoreDbContext OpenContext()
    {
        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("TOURCORE_TEST_POSTGRES"))
            .Options;
        return new TourCoreDbContext(options);
    }

    [TestMethod]
    public async Task Offer_check_prevents_another_session_from_archiving_the_type_until_commit()
    {
        await using var fixture = OpenContext();
        var type = new HotelExtraType("Lock test", null, null, false, DateTime.UtcNow);
        fixture.Add(type);
        await fixture.SaveChangesAsync();
        try
        {
            await using var reader = OpenContext();
            var repository = new HotelExtraTypeRepository(reader);
            await repository.WithLockedAsync(type.Id, async locked =>
            {
                Assert.IsFalse(locked.IsDisabled);
                await AssertWriteBlockedAsync(async writer =>
                {
                    var current = await writer.Set<HotelExtraType>().SingleAsync(x => x.Id == type.Id);
                    current.Update(current.Name, null, null, true, DateTime.UtcNow);
                });
                return true;
            }, CancellationToken.None);
            type.Update(type.Name, null, null, true, DateTime.UtcNow);
            await fixture.SaveChangesAsync();
        }
        finally
        {
            fixture.Remove(type);
            await fixture.SaveChangesAsync();
        }
    }

    [TestMethod]
    public async Task Deadline_check_prevents_another_session_from_changing_the_visa_until_commit()
    {
        await using var fixture = OpenContext();
        var now = DateTime.UtcNow;
        var country = new Country("XLV", "XLV", "XLV", "XV", "XLV", 1, now);
        fixture.Add(country);
        await fixture.SaveChangesAsync();
        try
        {
            var details = new ServiceItemDetails("Lock test", null, null, country.Id, null, null, null, null, false);
            var visa = new ServiceItem((int)ServiceTypeEnum.Visa, details, null, now, createBaseVariant: false);
            fixture.Add(visa);
            await fixture.SaveChangesAsync();
            try
            {
                await using var reader = OpenContext();
                var repository = new ServiceItemRepository(reader);
                await repository.WithLockedAsync(visa.Id, async locked =>
                {
                    Assert.AreEqual(country.Id, locked.CountryId);
                    await AssertWriteBlockedAsync(async writer =>
                    {
                        var current = await writer.ServiceItems.SingleAsync(x => x.Id == visa.Id);
                        current.Update(details with
                        {
                            IsDisabled = true
                        }, null, DateTime.UtcNow);
                    });
                    return true;
                }, CancellationToken.None);
                visa.Update(details with
                {
                    IsDisabled = true
                }, null, DateTime.UtcNow);
                await fixture.SaveChangesAsync();
            }
            finally
            {
                fixture.Remove(visa);
                await fixture.SaveChangesAsync();
            }
        }
        finally
        {
            fixture.Remove(country);
            await fixture.SaveChangesAsync();
        }
    }

    private async Task AssertWriteBlockedAsync(Func<TourCoreDbContext, Task> edit)
    {
        await using var writer = OpenContext();
        await using var transaction = await writer.Database.BeginTransactionAsync();
        await writer.Database.ExecuteSqlRawAsync("SET LOCAL lock_timeout = '350ms'");
        await edit(writer);
        try
        {
            await writer.SaveChangesAsync();
            Assert.Fail("Concurrent write completed while the parent was locked.");
        }
        catch (Exception exception) when (exception.GetBaseException() is PostgresException
        { SqlState: PostgresErrorCodes.LockNotAvailable })
        {
            // EF Core can wrap a transient PostgreSQL failure in InvalidOperationException.
        }
        await transaction.RollbackAsync();
    }
}

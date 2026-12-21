using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Application.Common;
using TourCore.Pricing.Application.PriceBlocks;
using TourCore.Pricing.Contracts.PriceBlocks;
using TourCore.Pricing.Domain.FlightPrices;
using TourCore.Pricing.Domain.PriceBlocks;
using TourCore.Pricing.Domain.PricePackages;
using TourCore.Pricing.Domain.Seasons;
using TourCore.Pricing.Domain.SPOTypes;
using TourCore.Pricing.Infrastructure.Postgres;
using TourCore.Pricing.Infrastructure.Postgres.Persistence;

namespace TourCore.Pricing.IntegrationTests;

[TestClass]
public sealed class PricePackageRepositoryTests
{
    private const string ConnectionStringVariable = "PRICING_TEST_POSTGRES";
    private ServiceProvider? _serviceProvider;
    private PricingDbContext? _dbContext;

    [TestInitialize]
    public async Task InitializeAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);
        if (string.IsNullOrWhiteSpace(connectionString))
            Assert.Inconclusive($"Set {ConnectionStringVariable} to a dedicated PostgreSQL test database.");

        var connectionBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        if (!(connectionBuilder.Database ?? string.Empty).Contains("test", StringComparison.OrdinalIgnoreCase))
            Assert.Fail("Integration tests require a database whose name contains 'test'.");

        var services = new ServiceCollection();
        services.AddPricingPostgresInfrastructure(connectionBuilder.ConnectionString);
        _serviceProvider = services.BuildServiceProvider();
        _dbContext = _serviceProvider.GetRequiredService<PricingDbContext>();
        await _dbContext.Database.MigrateAsync();
    }

    [TestCleanup]
    public async Task CleanupAsync()
    {
        if (_dbContext is not null)
        {
            _dbContext.PricePackages.RemoveRange(_dbContext.PricePackages);
            await _dbContext.SaveChangesAsync();
        }

        if (_serviceProvider is not null)
            await _serviceProvider.DisposeAsync();
    }

    [TestMethod]
    public async Task Repository_excludes_soft_deleted_packages()
    {
        var repository = _serviceProvider!.GetRequiredService<IPricePackageRepository>();
        var active = new PricePackage("Active", 1, false, "test-user", DateTime.UtcNow);
        var deleted = new PricePackage("Deleted", 1, false, "test-user", DateTime.UtcNow);
        deleted.Delete(DateTime.UtcNow);
        await repository.AddAsync(active, CancellationToken.None);
        await repository.AddAsync(deleted, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var result = await repository.ListAsync(null, null, null, CancellationToken.None);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Active", result[0].Name);
    }

    [TestMethod]
    public async Task Supplier_change_is_locked_after_first_price_and_archived_supplier_cannot_be_activated()
    {
        var db = _dbContext!;
        var services = _serviceProvider!;
        var context = new TestContextServices();
        var service = new PriceBlockService(
            services.GetRequiredService<IPriceBlockRepository>(),
            services.GetRequiredService<IPricePackageRepository>(),
            services.GetRequiredService<ISPOTypeRepository>(),
            context, context, context);
        var now = context.UtcNow;
        var package = new PricePackage("Test", 1, false, context.UserId, now);
        var season = new Season("Winter", "Winter", true, false, context.UserId, now);
        var spo = new SPOType("Ordinary", "Ordinary", context.UserId, now);
        var token = CancellationToken.None;
        db.AddRange(package, season, spo);
        await db.SaveChangesAsync();
        var block = new PriceBlock(package.Id, spo.Id, season.Id, 1, 1, 1, "Test", "T", "Description",
            null, null, null, null, null, null, false, context.UserId, now);
        try
        {
            db.Add(block);
            await db.SaveChangesAsync();
            UpdatePriceBlockRequest Request(int supplierId) => new()
            {
                PricePackageId = package.Id,
                SPOTypeId = spo.Id,
                SeasonId = season.Id,
                ServiceTypeId = 1,
                CurrencyId = 1,
                Name = "Test",
                PartnerId = supplierId
            };

            var updated = await service.UpdateAsync(block.Id, Request(2), token);
            Assert.IsTrue(updated.CanChangePartner);
            Assert.AreEqual(2, updated.PartnerId);
            // Локальная для соединения таблица сохраняет структуру цен без внешних ключей Catalog.
            await db.Database.OpenConnectionAsync();
            await db.Database.ExecuteSqlRawAsync(
                """CREATE TEMP TABLE "FlightPrices" (LIKE "FlightPrices" INCLUDING ALL)""");
            db.Add(new FlightPrice(block.Id, 1, 1, new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 2),
                127, null, null, null, null, 10m, 15m, 1, 1, context.UserId, now));
            await db.SaveChangesAsync();
            Assert.IsFalse((await service.GetAsync(block.Id, token)).CanChangePartner);
            await Assert.ThrowsExceptionAsync<SupplierChangeConflictException>(
                () => service.UpdateAsync(block.Id, Request(1), token));
            db.ChangeTracker.Clear();
            Assert.AreEqual(2, (await service.GetAsync(block.Id, token)).PartnerId);

            context.Status = SupplierStatus.Archived;
            await Assert.ThrowsExceptionAsync<ValidationException>(() => service.CopyAsync(block.Id, token));
            var activate = new ChangePriceBlockStateRequest { State = (byte)CostOfferState.ActivatedForNetto };
            await Assert.ThrowsExceptionAsync<ValidationException>(() => service.ChangeStateAsync(block.Id, activate, token));
            var deactivate = new ChangePriceBlockStateRequest { State = (byte)CostOfferState.Deactivated };
            await service.ChangeStateAsync(block.Id, deactivate, token);
        }
        finally
        {
            db.ChangeTracker.Clear();
            await db.Database.CloseConnectionAsync();
            await db.PriceBlocks.Where(x => x.Id == block.Id).ExecuteDeleteAsync();
            await db.Seasons.Where(x => x.Id == season.Id).ExecuteDeleteAsync();
            await db.SPOTypes.Where(x => x.Id == spo.Id).ExecuteDeleteAsync();
        }
    }

    private sealed class TestContextServices : ICurrentUser, IClock, ISupplierCatalog
    {
        public string UserId => "test-user";
        public DateTime UtcNow => DateTime.UtcNow;
        public SupplierStatus Status { get; set; } = SupplierStatus.Active;

        public Task<SupplierStatus> GetStatusAsync(int partnerId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Status);
        }
    }
}

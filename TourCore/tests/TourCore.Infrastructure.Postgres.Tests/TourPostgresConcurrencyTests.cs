using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using TourCore.Application.Common.Exceptions;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Tours;
using TourCore.Infrastructure.Postgres.Persistence;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class TourPostgresConcurrencyTests
{
    private const string ConnectionStringVariable = "TOURCORE_TEST_POSTGRES";

    [TestMethod]
    public async Task Second_context_cannot_save_stale_tour_revision()
    {
        var options = await CreateOptionsAsync();
        int tourId;
        int rateId;

        await using (var seed = new TourCoreDbContext(options))
        {
            var suffix = Guid.NewGuid().ToString("N")[..3].ToUpperInvariant();
            var rate = new Rate(suffix, $"Concurrency {suffix}", DateTime.UtcNow);
            seed.Rates.Add(rate);
            await seed.SaveChangesAsync();

            var tour = new Tour(
                $"Concurrency {suffix}",
                rate.Id,
                TourDateMode.ContinuousPeriod,
                DateTime.UtcNow.Date,
                DateTime.UtcNow.Date.AddDays(1),
                Array.Empty<DateTime>(),
                null,
                null,
                null,
                DateTime.UtcNow
            );
            seed.Tours.Add(tour);
            await seed.SaveChangesAsync();
            tourId = tour.Id;
            rateId = rate.Id;
        }

        try
        {
            await using var first = new TourCoreDbContext(options);
            await using var second = new TourCoreDbContext(options);
            var firstTour = await first.Tours.SingleAsync(tour => tour.Id == tourId);
            var staleTour = await second.Tours.SingleAsync(tour => tour.Id == tourId);

            firstTour.IncrementRevision();
            await new UnitOfWork(first, new ConcurrencyConflictRegistry())
                .SaveChangesAsync(CancellationToken.None);

            staleTour.IncrementRevision();
            var exception = await Assert.ThrowsExceptionAsync<ConflictException>(() =>
                new UnitOfWork(second, new ConcurrencyConflictRegistry())
                    .SaveChangesAsync(CancellationToken.None));

            Assert.AreEqual("tour_revision_conflict", exception.Code);
        }
        finally
        {
            await using var cleanup = new TourCoreDbContext(options);
            await cleanup.Tours.Where(tour => tour.Id == tourId).ExecuteDeleteAsync();
            await cleanup.Rates.Where(rate => rate.Id == rateId).ExecuteDeleteAsync();
        }
    }

    private static async Task<DbContextOptions<TourCoreDbContext>> CreateOptionsAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);
        if (string.IsNullOrWhiteSpace(connectionString))
            Assert.Inconclusive(
                $"Set {ConnectionStringVariable} to a dedicated PostgreSQL test database connection string."
            );

        var builder = new NpgsqlConnectionStringBuilder(connectionString!);
        if (!(builder.Database ?? string.Empty).Contains("test", StringComparison.OrdinalIgnoreCase))
            Assert.Fail("The PostgreSQL integration test database name must contain 'test'.");

        var options = new DbContextOptionsBuilder<TourCoreDbContext>()
            .UseNpgsql(builder.ConnectionString)
            .Options;
        await using var context = new TourCoreDbContext(options);
        await context.Database.MigrateAsync();
        return options;
    }
}

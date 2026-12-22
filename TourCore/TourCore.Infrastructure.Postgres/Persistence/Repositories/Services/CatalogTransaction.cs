using Microsoft.EntityFrameworkCore;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

internal static class CatalogTransaction
{
    internal static async Task<TResult> InTransactionAsync<TResult>(
        this TourCoreDbContext context, Func<Task<TResult>> action, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction != null)
            return await action();

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var result = await action();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}

using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Common.Exceptions;

namespace TourCore.Infrastructure.Postgres.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly TourCoreDbContext context;
    private readonly IConcurrencyConflictRegistry concurrencyConflicts;

    public UnitOfWork(
        TourCoreDbContext context,
        IConcurrencyConflictRegistry concurrencyConflicts)
    {
        this.context = context;
        this.concurrencyConflicts = concurrencyConflicts;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            var conflict = concurrencyConflicts.Resolve(
                exception.Entries.Select(entry => entry.Metadata.ClrType));
            throw new ConflictException(conflict.Message, conflict.Code);
        }
        catch (DbUpdateException exception) when (
            ConstraintErrors.Resolve(exception) is Exception error)
        {
            throw error;
        }
    }
}

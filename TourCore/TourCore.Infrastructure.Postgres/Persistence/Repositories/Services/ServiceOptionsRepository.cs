using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class ServiceOptionsRepository : IServiceOptionsRepository
{
    private readonly TourCoreDbContext _context;

    public ServiceOptionsRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<ServiceVariant> Query()
    {
        return _context.ServiceVariants;
    }

    public Task<ServiceType> GetDefinitionAsync(int typeId, CancellationToken cancellationToken)
    {
        return _context.ServiceTypes.AsNoTracking()
            .Include(x => x.Parameters).ThenInclude(x => x.Values)
            .SingleOrDefaultAsync(x => x.Id == typeId, cancellationToken);
    }

    public async Task<TResult> WithLocksAsync<TResult>(
        int typeId, int? itemId, Func<ServiceType, ServiceItem, Task<TResult>> action, CancellationToken cancellationToken)
    {
        await using var transaction = _context.Database.CurrentTransaction == null
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        // Lock first, then load the definitions with a fresh READ COMMITTED snapshot.
        var type = await _context.ServiceTypes
            .FromSqlInterpolated($"""SELECT * FROM "ServiceTypes" WHERE "Id" = {typeId} FOR UPDATE""")
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(ErrorMessages.ServiceTypeNotFound, ErrorCode.ServiceTypeNotFound);
        await _context.Entry(type).Collection(x => x.Parameters).Query()
            .Include(x => x.Values).LoadAsync(cancellationToken);

        ServiceItem item = null;
        if (itemId.HasValue)
        {
            item = await _context.ServiceItems
                .FromSqlInterpolated($"""SELECT * FROM "ServiceItems" WHERE "Id" = {itemId.Value} AND "ServiceTypeId" = {typeId} FOR UPDATE""")
                .SingleOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound);
        }

        var result = await action(type, item);
        if (transaction != null)
            await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public Task<int[]> FindAffectedAsync(int typeId, int[] required, int[] allowed, CancellationToken cancellationToken)
    {
        return _context.ServiceVariants
            .Where(x => !x.IsDisabled && _context.ServiceItems.Any(item =>
                item.Id == x.ServiceItemId && item.ServiceTypeId == typeId))
            .Where(x => x.Values.Any(v => !allowed.Contains(v.ValueId))
                || x.Values.Count(v => required.Contains(v.ParameterId)) != required.Length)
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }

    public Task<ServiceVariant> MatchAsync(int itemId, int[] valueIds, CancellationToken cancellationToken)
    {
        // Value IDs are globally unique. The composite FK proves parameter membership.
        return _context.ServiceVariants.Include(x => x.Values).Include(x => x.Coverage)
            .SingleOrDefaultAsync(x => x.ServiceItemId == itemId && x.Values.Count == valueIds.Length
                && x.Values.All(v => valueIds.Contains(v.ValueId)), cancellationToken);
    }

    public Task<ServiceVariant> GetVariantAsync(int itemId, int variantId, CancellationToken cancellationToken)
    {
        return _context.ServiceVariants.Include(x => x.Values).Include(x => x.Coverage)
            .SingleOrDefaultAsync(x => x.ServiceItemId == itemId && x.Id == variantId, cancellationToken);
    }
}

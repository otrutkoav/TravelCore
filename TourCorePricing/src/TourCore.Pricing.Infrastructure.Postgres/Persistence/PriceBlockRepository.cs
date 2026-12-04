using Microsoft.EntityFrameworkCore;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Domain.PriceBlocks;
using TourCore.Pricing.Contracts.PriceBlocks;
using TourCore.Pricing.Application.PriceBlocks;
using System.Linq.Expressions;

namespace TourCore.Pricing.Infrastructure.Postgres.Persistence;

internal sealed class PriceBlockRepository : IPriceBlockRepository
{
    private readonly PricingDbContext _dbContext;
    public PriceBlockRepository(PricingDbContext dbContext) { _dbContext = dbContext; }

    public async Task<IReadOnlyList<PriceBlock>> ListAsync(int? pricePackageId, CancellationToken cancellationToken)
    {
        var query = _dbContext.PriceBlocks.AsNoTracking();
        if (pricePackageId.HasValue)
            query = query.Where(item => item.PricePackageId == pricePackageId.Value);
        return await query.OrderByDescending(item => item.CreatedAt).ThenBy(item => item.Id).ToArrayAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<PriceBlock> Items, int TotalCount)> SearchAsync(PriceBlockSearch search, int pageSize, CancellationToken cancellationToken)
    {
        var query = _dbContext.PriceBlocks.AsNoTracking().Where(item => item.PricePackageId == search.PricePackageId);
        if (!string.IsNullOrWhiteSpace(search.Search))
        {
            var value = search.Search.Trim();
            query = query.Where(item => item.Name.Contains(value) || item.Code.Contains(value));
        }
        if (search.States is { Length: > 0 }) query = query.Where(item => search.States.Contains((byte)item.State));
        if (search.SeasonId.HasValue) query = query.Where(item => item.SeasonId == search.SeasonId.Value);
        if (search.SPOTypeId.HasValue) query = query.Where(item => item.SPOTypeId == search.SPOTypeId.Value);
        if (search.ServiceTypeId.HasValue) query = query.Where(item => item.ServiceTypeId == search.ServiceTypeId.Value);
        if (search.SaleDate.HasValue)
        {
            var value = Utc(search.SaleDate.Value);
            query = query.Where(item => (!item.SaleStartsAt.HasValue || item.SaleStartsAt <= value) && (!item.SaleEndsAt.HasValue || item.SaleEndsAt >= value));
        }
        if (search.CreatedFrom.HasValue) { var value = Utc(search.CreatedFrom.Value); query = query.Where(item => item.CreatedAt >= value); }
        if (search.ActivatedForNetFrom.HasValue) { var value = Utc(search.ActivatedForNetFrom.Value); query = query.Where(item => item.ActivatedForNetAt >= value); }
        if (search.ActivatedFrom.HasValue) { var value = Utc(search.ActivatedFrom.Value); query = query.Where(item => item.ActivatedAt >= value); }

        var totalCount = await query.CountAsync(cancellationToken);
        var ordered = Order(query, PriceBlockSortDefinition.Instance.Resolve(search.SortBy), search.SortDirection == PriceBlockSortDirection.Desc);
        var items = await ordered.ThenBy(item => item.Id)
            .Skip((search.Page - 1) * pageSize).Take(pageSize).ToArrayAsync(cancellationToken);
        return (items, totalCount);
    }

    private static DateTime Utc(DateTime value) => value.Kind == DateTimeKind.Unspecified
        ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
        : value.ToUniversalTime();

    private static IOrderedQueryable<PriceBlock> Order(IQueryable<PriceBlock> query, LambdaExpression expression, bool descending)
    {
        var method = descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);
        var call = Expression.Call(typeof(Queryable), method, new[] { typeof(PriceBlock), expression.ReturnType }, query.Expression, Expression.Quote(expression));
        return (IOrderedQueryable<PriceBlock>)query.Provider.CreateQuery<PriceBlock>(call);
    }

    public Task<PriceBlock?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.PriceBlocks.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public async Task AddAsync(PriceBlock priceBlock, CancellationToken cancellationToken)
    {
        await _dbContext.PriceBlocks.AddAsync(priceBlock, cancellationToken);
    }

    public void Remove(PriceBlock priceBlock) { _dbContext.PriceBlocks.Remove(priceBlock); }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

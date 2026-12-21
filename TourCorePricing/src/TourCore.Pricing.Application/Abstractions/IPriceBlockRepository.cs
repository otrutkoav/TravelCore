using TourCore.Pricing.Domain.PriceBlocks;
using TourCore.Pricing.Contracts.PriceBlocks;

namespace TourCore.Pricing.Application.Abstractions;

public interface IPriceBlockRepository
{
    Task<IReadOnlyList<PriceBlock>> ListAsync(int? pricePackageId, CancellationToken cancellationToken);
    Task<(IReadOnlyList<PriceBlock> Items, int TotalCount)> SearchAsync(PriceBlockSearch search, int pageSize, CancellationToken cancellationToken);
    Task<PriceBlock?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(PriceBlock priceBlock, CancellationToken cancellationToken);
    void Remove(PriceBlock priceBlock);
    Task<HashSet<int>> EmptyDraftIdsAsync(int[] ids, CancellationToken cancellationToken);
    Task SaveSupplierChangeAsync(PriceBlock block, int expectedPartnerId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

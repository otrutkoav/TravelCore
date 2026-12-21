using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IServiceOptionsRepository : IRepository<ServiceVariant>
{
    Task<ServiceType> GetDefinitionAsync(int typeId, CancellationToken cancellationToken);
    Task<TResult> WithLocksAsync<TResult>(
        int typeId, int? itemId, Func<ServiceType, ServiceItem, Task<TResult>> action, CancellationToken cancellationToken);
    Task<int[]> FindAffectedAsync(int typeId, int[] required, int[] allowed, CancellationToken cancellationToken);
    Task<ServiceVariant> MatchAsync(int itemId, int[] valueIds, CancellationToken cancellationToken);
    Task<ServiceVariant> GetVariantAsync(int itemId, int variantId, CancellationToken cancellationToken);
}

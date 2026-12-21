using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IServiceItemRepository : IRepository<ServiceItem>
{
    Task<ServiceItem> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task AddAsync(ServiceItem entity, CancellationToken cancellationToken);
}

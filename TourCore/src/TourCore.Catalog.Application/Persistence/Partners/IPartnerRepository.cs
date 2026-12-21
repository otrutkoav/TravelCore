using TourCore.Application.Common.Data;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Abstractions.Persistence.Partners;

public interface IPartnerRepository : IRepository<Partner>
{
    Task<Partner> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task AddAsync(Partner entity, CancellationToken cancellationToken);
}

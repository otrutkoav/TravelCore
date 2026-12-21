using TourCore.Application.Common.Data;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Abstractions.Persistence.Partners;

public interface IPartnerGroupRepository : IRepository<PartnerGroup>
{
    Task<PartnerGroup> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task AddAsync(PartnerGroup entity, CancellationToken cancellationToken);
}

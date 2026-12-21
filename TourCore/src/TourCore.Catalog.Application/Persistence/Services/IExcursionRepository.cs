using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IExcursionRepository : IRepository<Excursion>
{
    Task<Excursion> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> AllHotelsExistAsync(int[] ids, CancellationToken cancellationToken);
    Task<bool> AllTransportsExistAsync(int[] ids, CancellationToken cancellationToken);

    Task AddAsync(Excursion entity, CancellationToken cancellationToken);
}

using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IHotelExtraTypeRepository : IRepository<HotelExtraType>
{
    Task<TResult> WithLockedAsync<TResult>(
        int id, Func<HotelExtraType, Task<TResult>> action, CancellationToken cancellationToken);

    Task<HotelExtraType> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(HotelExtraType entity);
}

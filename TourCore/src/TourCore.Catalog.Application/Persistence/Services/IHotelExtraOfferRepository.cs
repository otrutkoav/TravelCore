using TourCore.Application.Common.Data;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Abstractions.Persistence.Services;

public interface IHotelExtraOfferRepository : IRepository<HotelExtraOffer>
{
    Task<HotelExtraOffer> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(HotelExtraOffer entity);
}

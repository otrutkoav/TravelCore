using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class HotelExtraOfferRepository : IHotelExtraOfferRepository
{
    private readonly TourCoreDbContext _context;

    public HotelExtraOfferRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<HotelExtraOffer> Query()
    {
        return _context.Set<HotelExtraOffer>();
    }

    public Task<HotelExtraOffer> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return Query().Include(x => x.Hotel).Include(x => x.ExtraType)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Add(HotelExtraOffer entity)
    {
        _context.Add(entity);
    }
}

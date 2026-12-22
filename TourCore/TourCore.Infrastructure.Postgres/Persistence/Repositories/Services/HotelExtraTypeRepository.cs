using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class HotelExtraTypeRepository : IHotelExtraTypeRepository
{
    private readonly TourCoreDbContext _context;

    public HotelExtraTypeRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<HotelExtraType> Query()
    {
        return _context.Set<HotelExtraType>();
    }

    public Task<TResult> WithLockedAsync<TResult>(
        int id, Func<HotelExtraType, Task<TResult>> action, CancellationToken cancellationToken)
    {
        return _context.InTransactionAsync(async () =>
        {
            var entity = await _context.Set<HotelExtraType>()
                .FromSqlInterpolated($"""SELECT * FROM "HotelExtraTypes" WHERE "Id" = {id} FOR SHARE""")
                .SingleOrDefaultAsync(cancellationToken);
            return await action(entity);
        }, cancellationToken);
    }

    public Task<HotelExtraType> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return Query()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Add(HotelExtraType entity)
    {
        _context.Add(entity);
    }
}

using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class ExcursionRepository : IExcursionRepository
{
    private readonly TourCoreDbContext _context;

    public ExcursionRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<Excursion> Query()
    {
        return _context.Excursions;
    }

    public Task<Excursion> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Excursions
            .Include(x => x.City)
            .Include(x => x.Transports)
            .Include(x => x.StartHotels)
            .AsSplitQuery()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> AllHotelsExistAsync(int[] ids, CancellationToken cancellationToken)
    {
        return ids.Length == 0 || await _context.Hotels.CountAsync(x => ids.Contains(x.Id), cancellationToken) == ids.Length;
    }

    public async Task<bool> AllTransportsExistAsync(int[] ids, CancellationToken cancellationToken)
    {
        return ids.Length == 0 || await _context.Transports.CountAsync(x => ids.Contains(x.Id), cancellationToken) == ids.Length;
    }

    public Task AddAsync(Excursion entity, CancellationToken cancellationToken)
    {
        _context.Excursions.Add(entity);
        return Task.CompletedTask;
    }
}

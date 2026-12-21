using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class ServiceItemRepository : IServiceItemRepository
{
    private readonly TourCoreDbContext _context;

    public ServiceItemRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<ServiceItem> Query()
    {
        return _context.ServiceItems;
    }

    public Task<ServiceItem> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.ServiceItems
            .Include(x => x.Country)
            .Include(x => x.City).ThenInclude(x => x.Country)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(ServiceItem entity, CancellationToken cancellationToken)
    {
        _context.ServiceItems.Add(entity);
        return Task.CompletedTask;
    }
}

using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class PartnerRepository : IPartnerRepository
{
    private readonly TourCoreDbContext _context;

    public PartnerRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<Partner> Query()
    {
        return _context.Partners;
    }

    public Task<Partner> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Partners
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Partner entity, CancellationToken cancellationToken)
    {
        _context.Partners.Add(entity);
        return Task.CompletedTask;
    }
}

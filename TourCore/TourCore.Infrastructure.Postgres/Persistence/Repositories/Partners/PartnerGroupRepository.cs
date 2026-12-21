using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class PartnerGroupRepository : IPartnerGroupRepository
{
    private readonly TourCoreDbContext _context;

    public PartnerGroupRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<PartnerGroup> Query()
    {
        return _context.PartnerGroups;
    }

    public Task<PartnerGroup> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.PartnerGroups
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PartnerGroup entity, CancellationToken cancellationToken)
    {
        _context.PartnerGroups.Add(entity);
        return Task.CompletedTask;
    }
}

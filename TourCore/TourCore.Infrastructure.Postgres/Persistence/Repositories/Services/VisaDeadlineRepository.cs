using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class VisaDeadlineRepository : IVisaDeadlineRepository
{
    private readonly TourCoreDbContext _context;

    public VisaDeadlineRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<VisaDeadline> Query()
    {
        return _context.Set<VisaDeadline>();
    }

    public Task<VisaDeadline> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return Query().Include(x => x.City)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Add(VisaDeadline entity)
    {
        _context.Add(entity);
    }
}

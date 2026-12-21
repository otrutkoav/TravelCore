using Microsoft.EntityFrameworkCore;
using TourCore.Application.Abstractions.Persistence.Services;
using TourCore.Domain.Geography.Entities;
using TourCore.Domain.Services.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories;

public sealed class VisaDocumentRepository : IVisaDocumentRepository
{
    private readonly TourCoreDbContext _context;

    public VisaDocumentRepository(TourCoreDbContext context)
    {
        _context = context;
    }

    public IQueryable<VisaDocument> Query()
    {
        return _context.Set<VisaDocument>();
    }

    public Task<VisaDocument> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return Query().Include(x => x.Countries)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Country[]> GetCountriesAsync(int[] ids, CancellationToken cancellationToken)
    {
        return _context.Countries.Where(x => ids.Contains(x.Id)).ToArrayAsync(cancellationToken);
    }

    public void Add(VisaDocument entity)
    {
        _context.Add(entity);
    }
}

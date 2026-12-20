using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories
{
    public class GeoPointClassRepository : IGeoPointClassRepository
    {
        private readonly TourCoreDbContext _context;

        public GeoPointClassRepository(TourCoreDbContext context)
        {
            _context = context;
        }

        public IQueryable<GeoPointClass> Query()
        {
            return _context.GeoPointClasses;
        }

        public async Task<GeoPointClass> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.GeoPointClasses.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            return _context.GeoPointClasses.AnyAsync(x => x.Id == id, cancellationToken);
        }

        public Task<bool> ExistsByNameAsync(
            int? exceptId,
            string name,
            CancellationToken cancellationToken)
        {
            return _context.GeoPointClasses.AnyAsync(
                x => x.Id != exceptId && x.Name == name,
                cancellationToken);
        }

        public Task AddAsync(GeoPointClass entity, CancellationToken cancellationToken)
        {
            _context.GeoPointClasses.Add(entity);
            return Task.CompletedTask;
        }

        public void Remove(GeoPointClass entity)
        {
            _context.GeoPointClasses.Remove(entity);
        }
    }
}

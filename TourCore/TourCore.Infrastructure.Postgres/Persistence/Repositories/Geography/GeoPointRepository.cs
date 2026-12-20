using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Infrastructure.Postgres.Persistence.Repositories
{
    public class GeoPointRepository : IGeoPointRepository
    {
        private readonly TourCoreDbContext _context;

        public GeoPointRepository(TourCoreDbContext context)
        {
            _context = context;
        }

        public IQueryable<GeoPoint> Query()
        {
            return _context.GeoPoints;
        }

        public async Task<GeoPoint> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.GeoPoints.FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public Task<bool> ExistsByNameAsync(
            int? exceptId,
            int classId,
            int cityId,
            string name,
            CancellationToken cancellationToken)
        {
            return _context.GeoPoints.AnyAsync(
                x => x.Id != exceptId && x.ClassId == classId && x.CityId == cityId && x.Name == name,
                cancellationToken);
        }

        public Task AddAsync(GeoPoint entity, CancellationToken cancellationToken)
        {
            _context.GeoPoints.Add(entity);
            return Task.CompletedTask;
        }

        public void Remove(GeoPoint entity)
        {
            _context.GeoPoints.Remove(entity);
        }
    }
}

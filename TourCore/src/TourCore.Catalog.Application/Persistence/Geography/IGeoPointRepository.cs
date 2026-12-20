using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Common.Data;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Abstractions.Persistence.Geography
{
    public interface IGeoPointRepository : IRepository<GeoPoint>
    {
        Task<GeoPoint> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsByNameAsync(
            int? exceptId,
            int classId,
            int cityId,
            string name,
            CancellationToken cancellationToken);

        Task AddAsync(GeoPoint entity, CancellationToken cancellationToken);

        void Remove(GeoPoint entity);
    }
}

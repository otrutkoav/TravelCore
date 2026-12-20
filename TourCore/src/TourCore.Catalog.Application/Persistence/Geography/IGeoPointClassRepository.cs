using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Common.Data;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Abstractions.Persistence.Geography
{
    public interface IGeoPointClassRepository : IRepository<GeoPointClass>
    {
        Task<GeoPointClass> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsByNameAsync(
            int? exceptId,
            string name,
            CancellationToken cancellationToken);

        Task AddAsync(GeoPointClass entity, CancellationToken cancellationToken);

        void Remove(GeoPointClass entity);
    }
}

using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.GeoPoints.DTOs;

namespace TourCore.Application.Geography.GeoPoints.Queries
{
    /// <summary>
    /// Запрос списка геоточек.
    /// </summary>
    public class GetGeoPointsQuery : PagedQuery
    {
        public GetGeoPointsQuery()
        {
            Filter = new GeoPointListFilter();
        }

        /// <summary>
        /// Фильтр списка геоточек.
        /// </summary>
        public GeoPointListFilter Filter { get; set; }
    }
}

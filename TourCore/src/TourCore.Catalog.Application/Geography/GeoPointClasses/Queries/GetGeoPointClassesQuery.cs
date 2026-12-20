using TourCore.Application.Common.Queries;
using TourCore.Application.Geography.GeoPointClasses.DTOs;

namespace TourCore.Application.Geography.GeoPointClasses.Queries
{
    /// <summary>
    /// Запрос списка классов геоточек.
    /// </summary>
    public class GetGeoPointClassesQuery : PagedQuery
    {
        public GetGeoPointClassesQuery()
        {
            Filter = new GeoPointClassListFilter();
        }

        /// <summary>
        /// Фильтр списка классов геоточек.
        /// </summary>
        public GeoPointClassListFilter Filter { get; set; }
    }
}

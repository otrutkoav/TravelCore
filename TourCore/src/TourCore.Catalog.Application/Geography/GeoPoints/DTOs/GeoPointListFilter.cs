namespace TourCore.Application.Geography.GeoPoints.DTOs
{
    /// <summary>
    /// Фильтр списка геоточек.
    /// </summary>
    public class GeoPointListFilter
    {
        /// <summary>
        /// Поиск по названию и английскому названию геоточки.
        /// </summary>
        public string Search { get; set; }

        /// <summary>Страна города.</summary>
        public int? CountryId { get; set; }

        /// <summary>Город.</summary>
        public int? CityId { get; set; }

        /// <summary>Класс геоточек.</summary>
        public int? ClassId { get; set; }
    }
}

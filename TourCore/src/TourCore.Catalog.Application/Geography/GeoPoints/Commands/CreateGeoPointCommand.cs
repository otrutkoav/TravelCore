namespace TourCore.Application.Geography.GeoPoints.Commands
{
    /// <summary>Создание геоточки.</summary>
    public class CreateGeoPointCommand
    {
        /// <summary>Идентификатор класса геоточек.</summary>
        public int ClassId { get; set; }
        /// <summary>Идентификатор города.</summary>
        public int CityId { get; set; }

        /// <summary>Название.</summary>
        public string Name { get; set; }
        /// <summary>Название на английском языке.</summary>
        public string NameEn { get; set; }
    }
}

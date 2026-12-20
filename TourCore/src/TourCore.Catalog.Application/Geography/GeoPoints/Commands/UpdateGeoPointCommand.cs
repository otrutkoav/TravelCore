namespace TourCore.Application.Geography.GeoPoints.Commands
{
    /// <summary>Изменение геоточки.</summary>
    public class UpdateGeoPointCommand
    {
        /// <summary>Идентификатор записи.</summary>
        public int Id { get; set; }
        /// <summary>Ожидаемая ревизия.</summary>
        public long ExpectedRevision { get; set; }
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

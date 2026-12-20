namespace TourCore.Contracts.Geography.GeoPoints
{
    /// <summary>Данные геоточки.</summary>
    public class GeoPointDto
    {
        /// <summary>Идентификатор записи.</summary>
        public int Id { get; set; }
        /// <summary>Ревизия записи.</summary>
        public long Revision { get; set; }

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

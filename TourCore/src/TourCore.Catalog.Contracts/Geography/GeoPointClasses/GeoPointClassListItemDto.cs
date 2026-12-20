namespace TourCore.Contracts.Geography.GeoPointClasses
{
    /// <summary>Данные класса геоточек.</summary>
    public class GeoPointClassListItemDto
    {
        /// <summary>Идентификатор записи.</summary>
        public int Id { get; set; }
        /// <summary>Ревизия записи.</summary>
        public long Revision { get; set; }

        /// <summary>Название.</summary>
        public string Name { get; set; }

        /// <summary>Название на английском языке.</summary>
        public string NameEn { get; set; }
    }
}

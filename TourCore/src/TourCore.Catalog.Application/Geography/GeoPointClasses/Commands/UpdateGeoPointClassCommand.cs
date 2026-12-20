namespace TourCore.Application.Geography.GeoPointClasses.Commands
{
    /// <summary>Изменение класса геоточек.</summary>
    public class UpdateGeoPointClassCommand
    {
        /// <summary>Идентификатор записи.</summary>
        public int Id { get; set; }
        /// <summary>Ожидаемая ревизия.</summary>
        public long ExpectedRevision { get; set; }

        /// <summary>Название.</summary>
        public string Name { get; set; }
        /// <summary>Название на английском языке.</summary>
        public string NameEn { get; set; }
    }
}

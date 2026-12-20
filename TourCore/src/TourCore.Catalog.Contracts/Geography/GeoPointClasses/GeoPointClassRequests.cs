namespace TourCore.Contracts.Geography.GeoPointClasses;

/// <summary>Создание класса геоточек.</summary>
public class CreateGeoPointClassRequest
{

    /// <summary>Название.</summary>
    public string Name { get; set; }
    /// <summary>Название на английском языке.</summary>
    public string NameEn { get; set; }
}

/// <summary>Изменение класса геоточек.</summary>
public sealed class UpdateGeoPointClassRequest : CreateGeoPointClassRequest
{
    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }
}

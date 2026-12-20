namespace TourCore.Contracts.Geography.GeoPoints;

/// <summary>Создание геоточки.</summary>
public class CreateGeoPointRequest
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

/// <summary>Изменение геоточки.</summary>
public sealed class UpdateGeoPointRequest : CreateGeoPointRequest
{
    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }
}

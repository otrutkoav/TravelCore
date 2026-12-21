namespace TourCore.Contracts.Services.ServiceItems;

/// <summary>Карточка услуги.</summary>
public sealed class ServiceItemDto
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }

    /// <summary>Класс услуги.</summary>
    public int ServiceTypeId { get; set; }

    /// <summary>Код в пределах класса.</summary>
    public string Code { get; set; }

    /// <summary>Страна, при выборе города определяется по городу.</summary>
    public int? CountryId { get; set; }

    /// <summary>Город.</summary>
    public int? CityId { get; set; }

    /// <summary>Местное время начала.</summary>
    public TimeOnly? TimeFrom { get; set; }

    /// <summary>Местное время окончания.</summary>
    public TimeOnly? TimeTo { get; set; }

    /// <summary>Смещение дня окончания относительно начала.</summary>
    public int? EndDayOffset { get; set; }

    /// <summary>Название страны.</summary>
    public string CountryName { get; set; }

    /// <summary>Название города.</summary>
    public string CityName { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Признак архива.</summary>
    public bool IsDisabled { get; set; }
}

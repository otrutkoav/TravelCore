namespace TourCore.Contracts.Services.Excursions;

/// <summary>Строка справочника экскурсий.</summary>
public class ExcursionListItemDto
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }

    /// <summary>Город проведения.</summary>
    public string CityName { get; set; }

    /// <summary>Место встречи.</summary>
    public string MeetingPoint { get; set; }

    /// <summary>Место окончания.</summary>
    public string EndPoint { get; set; }

    /// <summary>Возможность проведения без транспорта.</summary>
    public bool AllowsWithoutTransport { get; set; }

    /// <summary>Код экскурсии.</summary>
    public string Code { get; set; }

    /// <summary>Страна, при выборе города определяется по городу.</summary>
    public int CountryId { get; set; }

    /// <summary>Город.</summary>
    public int CityId { get; set; }

    /// <summary>Местное время начала.</summary>
    public TimeOnly? TimeFrom { get; set; }

    /// <summary>Местное время окончания.</summary>
    public TimeOnly? TimeTo { get; set; }

    /// <summary>Смещение дня окончания относительно начала.</summary>
    public int? EndDayOffset { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Признак архива.</summary>
    public bool IsDisabled { get; set; }
}

/// <summary>Полная карточка экскурсии.</summary>
public sealed class ExcursionDto : ExcursionListItemDto
{
    /// <summary>Описание экскурсии.</summary>
    public string Description { get; set; }

    /// <summary>Идентификаторы транспорта.</summary>
    public int[] TransportIds { get; set; }

    /// <summary>Идентификаторы отелей выезда.</summary>
    public int[] StartHotelIds { get; set; }
}

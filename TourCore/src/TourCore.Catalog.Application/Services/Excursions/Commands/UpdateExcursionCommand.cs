namespace TourCore.Application.Services.Excursions.Commands;

/// <summary>Изменение экскурсии.</summary>
public sealed class UpdateExcursionCommand
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ожидаемая ревизия.</summary>
    public long ExpectedRevision { get; set; }

    /// <summary>Место встречи.</summary>
    public string MeetingPoint { get; set; }

    /// <summary>Место окончания.</summary>
    public string EndPoint { get; set; }

    /// <summary>Описание экскурсии.</summary>
    public string Description { get; set; }

    /// <summary>Допускается проведение без транспорта.</summary>
    public bool? AllowsWithoutTransport { get; set; }

    /// <summary>Полный набор идентификаторов допустимого транспорта.</summary>
    public int[] TransportIds { get; set; }

    /// <summary>Полный набор отелей выезда. Пустой список отключает выезд из отелей.</summary>
    public int[] StartHotelIds { get; set; }

    /// <summary>Уникальный код экскурсии.</summary>
    public string Code { get; set; }

    /// <summary>Страна, при выборе города определяется по городу.</summary>
    public int? CountryId { get; set; }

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
    public bool? IsDisabled { get; set; }
}

using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.Excursions;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetExcursionsRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public ExcursionListFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class ExcursionListFilterRequest
{
    /// <summary>Поиск по названию или коду.</summary>
    public string Search
    {
        get; set;
    }

    /// <summary>Выезд из указанного отеля.</summary>
    public int? StartHotelId
    {
        get; set;
    }

    /// <summary>Доступный транспорт.</summary>
    public int? TransportId
    {
        get; set;
    }

    /// <summary>Возможность проведения без транспорта.</summary>
    public bool? AllowsWithoutTransport
    {
        get; set;
    }

    /// <summary>Страна, при выборе города определяется по городу.</summary>
    public int? CountryId
    {
        get; set;
    }

    /// <summary>Город.</summary>
    public int? CityId
    {
        get; set;
    }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

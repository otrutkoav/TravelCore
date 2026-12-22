using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.ServiceItems;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetServiceItemsRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public ServiceItemListFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class ServiceItemListFilterRequest
{
    /// <summary>Поиск по названию или коду.</summary>
    public string Search
    {
        get; set;
    }

    /// <summary>Класс услуги.</summary>
    public int? ServiceTypeId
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

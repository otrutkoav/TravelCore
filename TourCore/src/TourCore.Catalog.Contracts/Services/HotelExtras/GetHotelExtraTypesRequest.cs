using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.HotelExtras;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetHotelExtraTypesRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public HotelExtraTypeFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class HotelExtraTypeFilterRequest
{
    /// <summary>Название или код.</summary>
    public string Search
    {
        get; set;
    }

    /// <summary>В архиве.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

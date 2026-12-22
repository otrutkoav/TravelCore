using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.HotelExtras;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetHotelExtraOffersRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public HotelExtraOfferFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class HotelExtraOfferFilterRequest
{
    /// <summary>Название отеля, вид или описание.</summary>
    public string Search
    {
        get; set;
    }

    /// <summary>Страна.</summary>
    public int? CountryId
    {
        get; set;
    }

    /// <summary>Город.</summary>
    public int? CityId
    {
        get; set;
    }

    /// <summary>Отель.</summary>
    public int? HotelId
    {
        get; set;
    }

    /// <summary>Вид услуги.</summary>
    public int? ExtraTypeId
    {
        get; set;
    }

    /// <summary>Доступность с учётом архива вида.</summary>
    public bool? IsAvailable
    {
        get; set;
    }

    /// <summary>В архиве.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

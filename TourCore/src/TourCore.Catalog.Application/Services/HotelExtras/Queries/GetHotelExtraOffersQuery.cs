using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Queries;

/// <summary>Предложение дополнительной услуги отеля. Параметры страницы.</summary>
public sealed class GetHotelExtraOffersQuery : PagedQuery
{
    /// <summary>Условия отбора.</summary>
    public HotelExtraOfferFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class HotelExtraOfferFilter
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

public sealed record GetHotelExtraOfferQuery(int Id);

internal static class HotelExtraOfferSortDefinition
{
    public static readonly SortDefinition<HotelExtraOffer> Instance = new(
        new SortExpression<HotelExtraOffer>[]
        {
            new SortExpression<HotelExtraOffer, int>("id", x => x.Id),
            new SortExpression<HotelExtraOffer, int>("hotelId", x => x.HotelId),
            new SortExpression<HotelExtraOffer, int>("extraTypeId", x => x.ExtraTypeId),
            new SortExpression<HotelExtraOffer, bool>("isDisabled", x => x.IsDisabled),
            new SortExpression<HotelExtraOffer, bool>("isAvailable", x => (!x.IsDisabled && !x.ExtraType.IsDisabled))
        },
        (Expression<Func<HotelExtraOffer, int>>)(x => x.HotelId));
}

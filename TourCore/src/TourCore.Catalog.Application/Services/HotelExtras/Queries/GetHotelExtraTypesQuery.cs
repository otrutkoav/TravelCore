using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Queries;

/// <summary>Вид дополнительной услуги отеля. Параметры страницы.</summary>
public sealed class GetHotelExtraTypesQuery : PagedQuery
{
    /// <summary>Условия отбора.</summary>
    public HotelExtraTypeFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class HotelExtraTypeFilter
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

public sealed record GetHotelExtraTypeQuery(int Id);

internal static class HotelExtraTypeSortDefinition
{
    public static readonly SortDefinition<HotelExtraType> Instance = new(
        new SortExpression<HotelExtraType>[]
        {
            new SortExpression<HotelExtraType, int>("id", x => x.Id),
            new SortExpression<HotelExtraType, string>("name", x => x.Name),
            new SortExpression<HotelExtraType, string>("nameEn", x => x.NameEn),
            new SortExpression<HotelExtraType, string>("code", x => x.Code),
            new SortExpression<HotelExtraType, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<HotelExtraType, string>>)(x => x.Name));
}

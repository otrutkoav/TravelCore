using TourCore.Application.Common.Queries;

namespace TourCore.Application.Services.ServiceItems.Queries;

/// <summary>Страница справочника.</summary>
public sealed class GetServiceItemsQuery : PagedQuery
{
    /// <summary>Параметры отбора.</summary>
    public ServiceItemListFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class ServiceItemListFilter
{
    /// <summary>Поиск по названию или коду.</summary>
    public string Search { get; set; }

    /// <summary>Класс услуги.</summary>
    public int? ServiceTypeId { get; set; }

    /// <summary>Страна, при выборе города определяется по городу.</summary>
    public int? CountryId { get; set; }

    /// <summary>Город.</summary>
    public int? CityId { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

/// <summary>Чтение карточки услуги, включая архив.</summary>
public sealed record GetServiceItemByIdQuery(int Id);

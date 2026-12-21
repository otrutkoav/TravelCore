using TourCore.Application.Common.Queries;

namespace TourCore.Application.Partners.Queries;

/// <summary>Страница справочника.</summary>
public sealed class GetPartnerGroupsQuery : PagedQuery
{
    /// <summary>Параметры отбора.</summary>
    public PartnerGroupListFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class PartnerGroupListFilter
{
    /// <summary>Поиск по названию или коду.</summary>
    public string Search { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

/// <summary>Чтение карточки группы партнёров, включая архив.</summary>
public sealed record GetPartnerGroupByIdQuery(int Id);

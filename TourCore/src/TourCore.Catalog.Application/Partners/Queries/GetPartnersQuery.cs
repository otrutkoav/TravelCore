using TourCore.Application.Common.Queries;

namespace TourCore.Application.Partners.Queries;

/// <summary>Страница справочника.</summary>
public sealed class GetPartnersQuery : PagedQuery
{
    /// <summary>Параметры отбора.</summary>
    public PartnerListFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class PartnerListFilter
{
    /// <summary>Поиск по названию или коду.</summary>
    public string Search { get; set; }

    /// <summary>Точное название без учёта регистра для подсказки при создании.</summary>
    public string ExactName { get; set; }

    /// <summary>Идентификатор записи.</summary>
    public int? Id { get; set; }

    /// <summary>До ста идентификаторов для отображения ссылок, включая архивные записи.</summary>
    public int[] Ids { get; set; }

    /// <summary>Город регистрации.</summary>
    public int? CityId { get; set; }

    /// <summary>Страна регистрации.</summary>
    public int? CountryId { get; set; }

    /// <summary>Группа партнёра.</summary>
    public int? GroupId { get; set; }

    /// <summary>Роль Supplier или Agent.</summary>
    public string RoleCode { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

/// <summary>Чтение карточки партнёра, включая архив.</summary>
public sealed record GetPartnerByIdQuery(int Id);

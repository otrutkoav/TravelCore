namespace TourCore.Contracts.Partners;

/// <summary>Карточка партнёра.</summary>
public class PartnerDto
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Полное название.</summary>
    public string FullName { get; set; }

    /// <summary>Код партнёра.</summary>
    public string Code { get; set; }

    /// <summary>Город регистрации.</summary>
    public int? CityId { get; set; }

    /// <summary>Группа партнёра.</summary>
    public int? GroupId { get; set; }

    /// <summary>Полный набор ролей Supplier и Agent.</summary>
    public string[] RoleCodes { get; set; }

    /// <summary>Признак архива.</summary>
    public bool IsDisabled { get; set; }
}

/// <summary>Партнёр в списке с названиями справочных полей.</summary>
public sealed class PartnerListItemDto : PartnerDto
{
    /// <summary>Название города.</summary>
    public string CityName { get; set; }

    /// <summary>Название группы.</summary>
    public string GroupName { get; set; }
}

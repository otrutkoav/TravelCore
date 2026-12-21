namespace TourCore.Contracts.Partners;

/// <summary>Изменение партнёра.</summary>
public sealed class UpdatePartnerRequest
{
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
    public bool? IsDisabled { get; set; }
}

namespace TourCore.Contracts.Partners;

/// <summary>Изменение группы партнёров.</summary>
public sealed class UpdatePartnerGroupRequest
{
    /// <summary>Ревизия записи.</summary>
    public long Revision { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

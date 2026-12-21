namespace TourCore.Application.Partners.Commands;

/// <summary>Изменение группы партнёров.</summary>
public sealed class UpdatePartnerGroupCommand
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ожидаемая ревизия.</summary>
    public long ExpectedRevision { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

namespace TourCore.Application.Partners.Commands;

/// <summary>Создание группы партнёров.</summary>
public sealed class CreatePartnerGroupCommand
{
    /// <summary>Название.</summary>
    public string Name { get; set; }

    /// <summary>Название на английском.</summary>
    public string NameEn { get; set; }

    /// <summary>Признак архива.</summary>
    public bool? IsDisabled { get; set; }
}

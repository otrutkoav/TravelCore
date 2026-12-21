namespace TourCore.Contracts.Services.Visas;

/// <summary>Срок подачи документов.</summary>
public sealed class VisaDeadlineDto
{
    /// <summary>Идентификатор записи.</summary>
    public int Id { get; set; }

    /// <summary>Ревизия.</summary>
    public long Revision { get; set; }

    /// <summary>Визовая услуга.</summary>
    public int ServiceItemId { get; set; }

    /// <summary>Город подачи.</summary>
    public int CityId { get; set; }

    /// <summary>Дата приезда.</summary>
    public DateOnly ArrivalDate { get; set; }

    /// <summary>Последний день подачи включительно.</summary>
    public DateOnly SubmissionDate { get; set; }

    /// <summary>Архив.</summary>
    public bool IsDisabled { get; set; }

    /// <summary>Город подачи.</summary>
    public string CityName { get; set; }
}

/// <summary>Срок подачи документов. Для изменения передайте текущую ревизию.</summary>
public sealed class SaveVisaDeadlineRequest
{
    /// <summary>Визовая услуга.</summary>
    public int ServiceItemId { get; set; }

    /// <summary>Город подачи.</summary>
    public int CityId { get; set; }

    /// <summary>Дата приезда.</summary>
    public DateOnly ArrivalDate { get; set; }

    /// <summary>Последний день подачи включительно.</summary>
    public DateOnly SubmissionDate { get; set; }

    /// <summary>Архив.</summary>
    public bool? IsDisabled { get; set; }

    /// <summary>Ревизия для изменения.</summary>
    public long? Revision { get; set; }
}

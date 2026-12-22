using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.Visas;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetVisaDeadlinesRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public VisaDeadlineFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class VisaDeadlineFilterRequest
{
    /// <summary>Визовая услуга.</summary>
    public int? ServiceItemId
    {
        get; set;
    }

    /// <summary>Город подачи.</summary>
    public int? CityId
    {
        get; set;
    }

    /// <summary>Дата приезда.</summary>
    public DateOnly? ArrivalDate
    {
        get; set;
    }

    /// <summary>Последний день подачи включительно.</summary>
    public DateOnly? SubmissionDate
    {
        get; set;
    }

    /// <summary>Архив.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

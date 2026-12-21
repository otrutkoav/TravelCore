using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Queries;

/// <summary>Срок подачи документов. Параметры страницы.</summary>
public sealed class GetVisaDeadlinesQuery : PagedQuery
{
    /// <summary>Условия отбора.</summary>
    public VisaDeadlineFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class VisaDeadlineFilter
{
    /// <summary>Визовая услуга.</summary>
    public int? ServiceItemId { get; set; }

    /// <summary>Город подачи.</summary>
    public int? CityId { get; set; }

    /// <summary>Дата приезда.</summary>
    public DateOnly? ArrivalDate { get; set; }

    /// <summary>Последний день подачи включительно.</summary>
    public DateOnly? SubmissionDate { get; set; }

    /// <summary>Архив.</summary>
    public bool? IsDisabled { get; set; }
}

public sealed record GetVisaDeadlineQuery(int Id);

internal static class VisaDeadlineSortDefinition
{
    public static readonly SortDefinition<VisaDeadline> Instance = new(
        new SortExpression<VisaDeadline>[]
        {
            new SortExpression<VisaDeadline, int>("id", x => x.Id),
            new SortExpression<VisaDeadline, int>("serviceItemId", x => x.ServiceItemId),
            new SortExpression<VisaDeadline, int>("cityId", x => x.CityId),
            new SortExpression<VisaDeadline, DateOnly>("arrivalDate", x => x.ArrivalDate),
            new SortExpression<VisaDeadline, DateOnly>("submissionDate", x => x.SubmissionDate),
            new SortExpression<VisaDeadline, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<VisaDeadline, DateOnly>>)(x => x.ArrivalDate));
}

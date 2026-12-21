using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Visas.Queries;

/// <summary>Визовый документ. Параметры страницы.</summary>
public sealed class GetVisaDocumentsQuery : PagedQuery
{
    /// <summary>Условия отбора.</summary>
    public VisaDocumentFilter Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class VisaDocumentFilter
{
    /// <summary>Часть названия.</summary>
    public string Search { get; set; }

    /// <summary>Страна назначения.</summary>
    public int? CountryId { get; set; }

    /// <summary>Архив.</summary>
    public bool? IsDisabled { get; set; }
}

public sealed record GetVisaDocumentQuery(int Id);

internal static class VisaDocumentSortDefinition
{
    public static readonly SortDefinition<VisaDocument> Instance = new(
        new SortExpression<VisaDocument>[]
        {
            new SortExpression<VisaDocument, int>("id", x => x.Id),
            new SortExpression<VisaDocument, string>("name", x => x.Name),
            new SortExpression<VisaDocument, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<VisaDocument, string>>)(x => x.Name));
}

using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceOptions.Queries;

/// <summary>Определение параметров класса с актуальной ревизией.</summary>
public sealed record GetParametersQuery(int ServiceTypeId);

/// <summary>Карточка варианта конкретной услуги.</summary>
/// <param name="ServiceItemId">Услуга.</param>
/// <param name="VariantId">Вариант.</param>
public sealed record GetServiceVariantQuery(int ServiceItemId, int VariantId);

/// <summary>Страница вариантов одной услуги.</summary>
public sealed class GetServiceVariantsQuery : PagedQuery
{
    /// <summary>Идентификатор услуги из маршрута.</summary>
    public int ServiceItemId
    {
        get; set;
    }
    /// <summary>Фильтры вариантов.</summary>
    public ServiceVariantFilter Filter { get; set; } = new();
}

/// <summary>Фильтры по состоянию и значению параметра.</summary>
public sealed class ServiceVariantFilter
{
    /// <summary>Включить только архивные или только действующие варианты.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
    /// <summary>Содержит это значение справочника.</summary>
    public int? ValueId
    {
        get; set;
    }
}

internal static class ServiceVariantSortDefinition
{
    public static readonly SortDefinition<ServiceVariant> Instance = new(
        new SortExpression<ServiceVariant>[]
        {
            new SortExpression<ServiceVariant, int>("id", x => x.Id),
            new SortExpression<ServiceVariant, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<ServiceVariant, int>>)(x => x.Id));
}

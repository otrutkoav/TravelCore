using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.ServiceOptions;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetServiceVariantsRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public ServiceVariantFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class ServiceVariantFilterRequest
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

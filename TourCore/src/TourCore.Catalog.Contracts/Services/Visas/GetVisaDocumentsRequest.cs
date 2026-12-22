using TourCore.Contracts.Common;

namespace TourCore.Contracts.Services.Visas;

/// <summary>Параметры запроса списка.</summary>
public sealed class GetVisaDocumentsRequest : CatalogListRequest
{
    /// <summary>Условия отбора.</summary>
    public VisaDocumentFilterRequest Filter { get; set; } = new();
}

/// <summary>Фильтры справочника.</summary>
public sealed class VisaDocumentFilterRequest
{
    /// <summary>Часть названия.</summary>
    public string Search
    {
        get; set;
    }

    /// <summary>Страна назначения.</summary>
    public int? CountryId
    {
        get; set;
    }

    /// <summary>Архив.</summary>
    public bool? IsDisabled
    {
        get; set;
    }
}

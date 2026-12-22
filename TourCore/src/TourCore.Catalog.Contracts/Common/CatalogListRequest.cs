namespace TourCore.Contracts.Common;

/// <summary>Направление сортировки списка.</summary>
public enum CatalogSortDirection
{
    /// <summary>По возрастанию.</summary>
    Asc = 0,

    /// <summary>По убыванию.</summary>
    Desc = 1
}

/// <summary>Входные параметры. Нормализацию и ограничение страницы выполняет PagedQuery.</summary>
public abstract class CatalogListRequest
{
    /// <summary>Номер страницы с единицы.</summary>
    public int Page
    {
        get; set;
    }

    /// <summary>Размер страницы, по умолчанию 20, максимум 100.</summary>
    public int PageSize
    {
        get; set;
    }

    /// <summary>Поле сортировки.</summary>
    public string SortBy
    {
        get; set;
    }

    /// <summary>Направление сортировки.</summary>
    public CatalogSortDirection SortDirection
    {
        get; set;
    }
}

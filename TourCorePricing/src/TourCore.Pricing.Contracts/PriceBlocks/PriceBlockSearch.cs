namespace TourCore.Pricing.Contracts.PriceBlocks;

/// <summary>Фильтр и пагинация списка ценовых блоков.</summary>
public sealed class PriceBlockSearch
{
    public int PricePackageId { get; init; }
    public string? Search { get; init; }
    public byte[]? States { get; init; }
    public int? SeasonId { get; init; }
    public int? SPOTypeId { get; init; }
    public int? ServiceTypeId { get; init; }
    public DateTime? SaleDate { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? ActivatedForNetFrom { get; init; }
    public DateTime? ActivatedFrom { get; init; }
    public int Page { get; init; } = 1;
    public string SortBy { get; init; } = "CreatedAt";
    public PriceBlockSortDirection SortDirection { get; init; } = PriceBlockSortDirection.Desc;
}
public enum PriceBlockSortDirection : byte { Asc = 0, Desc = 1 }

public sealed class PriceBlockPage
{
    public IReadOnlyList<PriceBlockDto> Items { get; init; } = Array.Empty<PriceBlockDto>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

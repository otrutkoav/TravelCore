using System.ComponentModel.DataAnnotations;

namespace TourCore.Search.Api;

public sealed class SearchRateLimitOptions
{
    public const string SectionName = "RateLimiting:PublicSearch";

    [Range(1, 1000)]
    public int SearchPermitLimit { get; set; } = 20;

    [Range(1, 5000)]
    public int FiltersPermitLimit { get; set; } = 60;

    [Range(1, 3600)]
    public int WindowSeconds { get; set; } = 60;
}

public static class SearchRateLimitPolicies
{
    public const string Search = "public-search";
    public const string Filters = "public-search-filters";
}

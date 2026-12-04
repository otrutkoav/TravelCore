using System.ComponentModel.DataAnnotations;

namespace TourCore.Identity.Api;

public sealed class LoginRateLimitOptions
{
    public const string SectionName = "RateLimiting:Login";

    [Range(1, 1000)]
    public int PermitLimit { get; set; } = 5;

    [Range(1, 3600)]
    public int WindowSeconds { get; set; } = 60;
}

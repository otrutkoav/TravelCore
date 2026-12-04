using System.Text.Json.Serialization;

namespace TourCore.Identity.Api;

public sealed record IdentityApiErrorResponse(
    [property: JsonPropertyName("Code")] string Code,
    [property: JsonPropertyName("Message")] string Message,
    [property: JsonPropertyName("Details")] object? Details,
    [property: JsonPropertyName("TraceId")] string TraceId);

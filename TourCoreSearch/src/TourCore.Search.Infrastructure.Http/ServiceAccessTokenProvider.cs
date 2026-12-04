using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace TourCore.Search.Infrastructure.Http;

internal interface IServiceAccessTokenProvider
{
    Task<string> GetAsync(CancellationToken cancellationToken);
}

internal sealed class ServiceAccessTokenProvider(IHttpClientFactory clients, IOptions<SearchServicesOptions> options) : IServiceAccessTokenProvider
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private string? token;
    private DateTimeOffset expiresAt;

    public async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        if (token is not null && expiresAt > DateTimeOffset.UtcNow.AddMinutes(1)) return token;
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (token is not null && expiresAt > DateTimeOffset.UtcNow.AddMinutes(1)) return token;
            var settings = options.Value;
            using var response = await clients.CreateClient("Identity").PostAsJsonAsync("/api/v1/auth/login", new { settings.Username, settings.Password }, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken) ?? throw new InvalidOperationException("Identity returned an empty token response.");
            token = result.access_token;
            expiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(60, result.expires_in));
            return token;
        }
        finally { gate.Release(); }
    }

    private sealed record TokenResponse(string access_token, int expires_in);
}

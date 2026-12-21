using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Application.Common;

namespace TourCore.Pricing.Infrastructure.Http;

/// <summary>Проверка роли по публичному контракту Admin API с отдельным доступом на чтение.</summary>
public sealed class SupplierCatalogClient : ISupplierCatalog
{
    private readonly HttpClient _client;
    private readonly Uri _tokenEndpoint;
    private readonly string _secret;

    public SupplierCatalogClient(HttpClient client, Uri tokenEndpoint, string secret)
    {
        _client = client;
        _tokenEndpoint = tokenEndpoint;
        _secret = secret;
    }

    public async Task<SupplierStatus> GetStatusAsync(int partnerId, CancellationToken cancellationToken)
    {
        try
        {
            using var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "catalog-reader",
                ["client_secret"] = _secret,
                ["scope"] = "tourcore.admin"
            });
            using var auth = await _client.PostAsync(_tokenEndpoint, form, cancellationToken);
            auth.EnsureSuccessStatusCode();
            var token = await auth.Content.ReadFromJsonAsync<Token>(cancellationToken);
            if (string.IsNullOrWhiteSpace(token?.AccessToken))
                throw new SupplierUnavailableException();

            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/v1/services/partners/{partnerId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
            using var response = await _client.SendAsync(request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var error = await response.Content.ReadFromJsonAsync<CatalogError>(cancellationToken);
                if (error?.Code == "partner_not_found")
                    return SupplierStatus.Missing;
            }

            response.EnsureSuccessStatusCode();
            var partner = await response.Content.ReadFromJsonAsync<Partner>(cancellationToken);
            if (partner?.Id != partnerId || partner.IsDisabled == null || partner.RoleCodes == null)
                throw new SupplierUnavailableException();
            if (partner.IsDisabled.Value)
                return SupplierStatus.Archived;

            return partner.RoleCodes.Contains("Supplier") ? SupplierStatus.Active : SupplierStatus.NotSupplier;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new SupplierUnavailableException();
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException or FormatException)
        {
            throw new SupplierUnavailableException();
        }
    }

    private sealed record Token([property: JsonPropertyName("access_token")] string? AccessToken);
    private sealed record CatalogError(string? Code);
    private sealed record Partner(int Id, bool? IsDisabled, string[]? RoleCodes);
}

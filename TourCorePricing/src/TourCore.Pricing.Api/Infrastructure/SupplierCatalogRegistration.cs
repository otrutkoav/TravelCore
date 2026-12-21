using Microsoft.Extensions.Options;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Infrastructure.Http;

namespace TourCore.Pricing.Api.Infrastructure;

internal sealed class SupplierCatalogOptions
{
    public string BaseUrl { get; set; } = "";
    public string TokenUrl { get; set; } = "";
    public string ClientSecret { get; set; } = "";
}

internal static class SupplierCatalogRegistration
{
    public static void AddSupplierCatalog(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SupplierCatalogOptions>()
            .Bind(configuration.GetSection("Catalog"))
            .Validate(x => IsHttps(x.BaseUrl) && IsHttps(x.TokenUrl), "Catalog requires HTTPS BaseUrl and TokenUrl.")
            .Validate(x => x.ClientSecret.Length >= 32, "Set Catalog:ClientSecret for catalog-reader.")
            .ValidateOnStart();

        services.AddHttpClient("SupplierCatalog", (provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<SupplierCatalogOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
                client.Timeout = TimeSpan.FromSeconds(8);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            })
            .AddTypedClient<ISupplierCatalog>((client, provider) =>
            {
                var options = provider.GetRequiredService<IOptions<SupplierCatalogOptions>>().Value;
                return new SupplierCatalogClient(client, new Uri(options.TokenUrl), options.ClientSecret);
            });
    }

    private static bool IsHttps(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0
            && uri.Query.Length == 0 && uri.Fragment.Length == 0;
    }
}

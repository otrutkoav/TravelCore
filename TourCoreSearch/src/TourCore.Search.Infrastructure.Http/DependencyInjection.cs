using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using TourCore.Search.Application;

namespace TourCore.Search.Infrastructure.Http;

public static class DependencyInjection
{
    public static IServiceCollection AddSearchHttpInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);
        services.AddOptions<SearchServicesOptions>().Bind(configuration.GetSection("Services"))
            .Validate(options => Uri.TryCreate(options.TourCore, UriKind.Absolute, out _), "Services:TourCore must be an absolute URL.")
            .Validate(options => Uri.TryCreate(options.Pricing, UriKind.Absolute, out _), "Services:Pricing must be an absolute URL.")
            .Validate(options => Uri.TryCreate(options.Identity, UriKind.Absolute, out _), "Services:Identity must be an absolute URL.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Username), "Services:Username is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Password), "Services:Password is required.")
            .Validate(options => options.TimeoutSeconds is >= 1 and <= 300,
                "Services:TimeoutSeconds must be between 1 and 300.")
            .Validate(options => !options.AllowUntrustedDevelopmentCertificates || environment.IsDevelopment(),
                "Services:AllowUntrustedDevelopmentCertificates can only be enabled in Development.")
            .ValidateOnStart();
        services.AddSingleton<IServiceAccessTokenProvider, ServiceAccessTokenProvider>();
        services.AddTransient<ForwardAuthorizationHandler>();
        services.AddHttpClient("Identity", ConfigureClient(options => options.Identity))
            .ConfigurePrimaryHttpMessageHandler(provider => CreateHandler(provider.GetRequiredService<IOptions<SearchServicesOptions>>().Value));
        services.AddHttpClient("TourCore", ConfigureClient(options => options.TourCore))
            .ConfigurePrimaryHttpMessageHandler(provider => CreateHandler(provider.GetRequiredService<IOptions<SearchServicesOptions>>().Value))
            .AddHttpMessageHandler<ForwardAuthorizationHandler>();
        services.AddHttpClient("Pricing", ConfigureClient(options => options.Pricing))
            .ConfigurePrimaryHttpMessageHandler(provider => CreateHandler(provider.GetRequiredService<IOptions<SearchServicesOptions>>().Value))
            .AddHttpMessageHandler<ForwardAuthorizationHandler>();
        services.AddScoped<ISearchDataGateway, HttpSearchDataGateway>();
        return services;
    }

    private static Action<IServiceProvider, HttpClient> ConfigureClient(
        Func<SearchServicesOptions, string> address) =>
        (provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<SearchServicesOptions>>().Value;
            client.BaseAddress = new Uri(address(options));
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        };

    private static HttpClientHandler CreateHandler(SearchServicesOptions options)
    {
        var handler = new HttpClientHandler();
        if (options.AllowUntrustedDevelopmentCertificates)
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        return handler;
    }
}

public sealed class SearchServicesOptions
{
    public string TourCore { get; init; } = "https://localhost:7079";
    public string Pricing { get; init; } = "https://localhost:7282";
    public string Identity { get; init; } = "https://localhost:7180";
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool AllowUntrustedDevelopmentCertificates { get; init; }
    public int TimeoutSeconds { get; init; } = 30;
}

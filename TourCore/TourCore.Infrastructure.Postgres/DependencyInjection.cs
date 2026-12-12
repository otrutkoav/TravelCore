using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Common.Data;
using TourCore.Product.Application.Abstractions.Catalog;

namespace TourCore.Infrastructure.Postgres;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgresInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<PostgresOptions>()
            .Configure(options => options.TourCoreDb =
                configuration[$"{PostgresOptions.SectionName}:TourCoreDb"] ?? string.Empty)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.TourCoreDb),
                "ConnectionStrings:TourCoreDb is required.")
            .ValidateOnStart();
        services.AddDbContext<TourCoreDbContext>((provider, options) => options.UseNpgsql(
            provider.GetRequiredService<IOptions<PostgresOptions>>().Value.TourCoreDb));
        services.AddSingleton<IConcurrencyConflictRegistry, ConcurrencyConflictRegistry>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IQuerySpecificationExecutor, EfCoreQuerySpecificationExecutor>();
        services.AddScoped<IProductCatalogReferences, ProductCatalogReferences>();

        var repositoryInterfaceNamespace = "TourCore.Application.Abstractions.Persistence";
        var repositoryTypes = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsClass: true })
            .Select(type => new
            {
                Implementation = type,
                Services = type.GetInterfaces()
                    .Where(service => service.Namespace?.StartsWith(repositoryInterfaceNamespace, StringComparison.Ordinal) == true)
                    .ToArray()
            })
            .Where(registration => registration.Services.Length > 0);

        foreach (var registration in repositoryTypes)
        foreach (var service in registration.Services)
            services.AddScoped(service, registration.Implementation);

        return services;
    }
}

public sealed class PostgresOptions
{
    public const string SectionName = "ConnectionStrings";

    public string TourCoreDb { get; set; } = string.Empty;
}

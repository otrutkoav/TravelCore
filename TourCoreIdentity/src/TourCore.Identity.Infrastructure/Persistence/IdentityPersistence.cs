using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace TourCore.Identity.Infrastructure.Persistence;

public sealed class IdentityDatabaseOptions
{
    public const string SectionName = "ConnectionStrings";
    public string IdentityDb { get; set; } = string.Empty;

    public static bool IsLocal(string? connection)
    {
        return IsDedicatedDatabase(connection) &&
            new NpgsqlConnectionStringBuilder(connection).Host is "localhost" or "127.0.0.1" or "::1";
    }

    public static bool IsDedicatedDatabase(string? connection)
    {
        if (string.IsNullOrWhiteSpace(connection))
            return false;

        try
        {
            var settings = new NpgsqlConnectionStringBuilder(connection);
            return settings.Database == "TourCoreIdentityDb" &&
                   settings.Username == "tourcore_identity" &&
                   !string.IsNullOrWhiteSpace(settings.Host);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}

public static class IdentityPersistence
{
    public static IServiceCollection AddIdentityPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<IdentityDatabaseOptions>()
            .Configure(options => options.IdentityDb =
                configuration[$"{IdentityDatabaseOptions.SectionName}:IdentityDb"] ?? string.Empty)
            .Validate(
                options => IdentityDatabaseOptions.IsDedicatedDatabase(options.IdentityDb),
                "ConnectionStrings:IdentityDb must target TourCoreIdentityDb as tourcore_identity.")
            .ValidateOnStart();

        services.AddDbContext<IdentityDbContext>((provider, options) => options
            .UseNpgsql(provider.GetRequiredService<
                Microsoft.Extensions.Options.IOptions<IdentityDatabaseOptions>>().Value.IdentityDb)
            .UseOpenIddict());
        services.AddIdentityCore<IdentityUser>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.User.RequireUniqueEmail = true;
                options.Tokens.PasswordResetTokenProvider = RecoveryTokenProvider.ProviderName;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<IdentityDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders()
            .AddTokenProvider<RecoveryTokenProvider>(RecoveryTokenProvider.ProviderName);

        services.AddHealthChecks().AddDbContextCheck<IdentityDbContext>(
            "identity-postgres",
            tags: ["ready"]);
        return services;
    }
}

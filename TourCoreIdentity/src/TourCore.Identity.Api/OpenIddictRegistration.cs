using System.Security.Cryptography.X509Certificates;
using static OpenIddict.Server.OpenIddictServerEvents;
using OpenIddict.Abstractions;
using TourCore.Identity.Infrastructure.Persistence;

namespace TourCore.Identity.Api;

public sealed class IdentityServerOptions
{
    public const string SectionName = "IdentityServer";
    public bool EnablePasswordCompatibilityFlow { get; set; }
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 14;
    public string EncryptionCertificatePath { get; set; } = string.Empty;
    public string EncryptionCertificatePassword { get; set; } = string.Empty;
    public string CertificatePath { get; set; } = string.Empty;
    public string CertificatePassword { get; set; } = string.Empty;
}

public static class OpenIddictRegistration
{
    public static IServiceCollection AddTourCoreOpenIddict(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddOptions<IdentityServerOptions>()
            .Bind(configuration.GetSection(IdentityServerOptions.SectionName))
            .Validate(options => options.AccessTokenMinutes is >= 1 and <= 60,
                "IdentityServer:AccessTokenMinutes must be between 1 and 60.")
            .Validate(options => options.RefreshTokenDays is >= 1 and <= 30,
                "IdentityServer:RefreshTokenDays must be between 1 and 30.")
            .Validate(options => environment.IsDevelopment() ||
                                 (!string.IsNullOrWhiteSpace(options.CertificatePath) &&
                                  File.Exists(options.CertificatePath) &&
                                  File.Exists(options.EncryptionCertificatePath)),
                "Configure signing and encryption certificate paths.")
            .ValidateOnStart();

        var settings = configuration.GetSection(IdentityServerOptions.SectionName)
            .Get<IdentityServerOptions>() ?? new IdentityServerOptions();
        services.AddOpenIddict()
            .AddCore(options => options.UseEntityFrameworkCore()
                .UseDbContext<IdentityDbContext>())
            .AddServer(options =>
            {
                options.AddEventHandler<ApplyTokenResponseContext>(handler =>
                    handler.UseScopedHandler<ProtocolAudit>().SetOrder(int.MinValue + 1000));
                options.AddEventHandler<ApplyRevocationResponseContext>(handler =>
                    handler.UseScopedHandler<ProtocolAudit>().SetOrder(int.MinValue + 1000));

                options.SetAuthorizationEndpointUris("connect/authorize")
                    .SetTokenEndpointUris("connect/token")
                    .SetRevocationEndpointUris("connect/revoke")
                    .SetEndSessionEndpointUris("connect/logout")
                    .DisableAccessTokenEncryption()
                    .AllowAuthorizationCodeFlow()
                    .RequireProofKeyForCodeExchange()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .RegisterScopes(
                        OpenIddictConstants.Scopes.OpenId,
                        OpenIddictConstants.Scopes.OfflineAccess,
                        ManagementAuthorization.Scope,
                        "tourcore.admin")
                    .SetAccessTokenLifetime(TimeSpan.FromMinutes(settings.AccessTokenMinutes))
                    .SetRefreshTokenLifetime(TimeSpan.FromDays(settings.RefreshTokenDays));

                if (environment.IsDevelopment())
                {
                    if (settings.EnablePasswordCompatibilityFlow)
                        options.AllowPasswordFlow().AcceptAnonymousClients();

                    options.AddDevelopmentEncryptionCertificate()
                        .AddDevelopmentSigningCertificate();
                }
                else
                {
                    var certificate = X509CertificateLoader.LoadPkcs12FromFile(
                        settings.CertificatePath,
                        settings.CertificatePassword);
                    var encryption = X509CertificateLoader.LoadPkcs12FromFile(
                        settings.EncryptionCertificatePath,
                        settings.EncryptionCertificatePassword);
                    if (certificate.Thumbprint == encryption.Thumbprint)
                        throw new InvalidOperationException("Signing and encryption certificates must be distinct.");

                    options.AddEncryptionCertificate(encryption)
                        .AddSigningCertificate(certificate);
                }

                var host = options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough()
                    .EnableTokenEndpointPassthrough();
                if (environment.IsDevelopment())
                    host.DisableTransportSecurityRequirement();
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.AddAudiences(ManagementAuthorization.Audience);
                options.EnableTokenEntryValidation();
                options.UseAspNetCore();
            });
        return services;
    }
}

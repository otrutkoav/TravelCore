using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace TourCore.Admin.Api.Infrastructure;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddTourCoreAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtAuthenticationOptions>()
            .Bind(configuration.GetSection(JwtAuthenticationOptions.SectionName))
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Audience),
                "Authentication:Jwt:Audience is required.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Authority) ||
                            !string.IsNullOrWhiteSpace(settings.Issuer),
                "Authentication:Jwt:Issuer is required for symmetric JWT validation.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Authority) ||
                            settings.SigningKey is { Length: >= 32 },
                "Authentication:Jwt:SigningKey must contain at least 32 characters.")
            .ValidateOnStart();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtAuthenticationOptions>>((options, settingsAccessor) =>
            {
                var settings = settingsAccessor.Value;
                options.MapInboundClaims = false;
                options.RequireHttpsMetadata = settings.RequireHttpsMetadata;

                if (!string.IsNullOrWhiteSpace(settings.Authority))
                {
                    options.Authority = settings.Authority.TrimEnd('/');
                    options.Audience = settings.Audience;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = "role"
                    };
                    return;
                }

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(settings.SigningKey)),
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = "role"
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build())
            .AddPolicy(AuthorizationPolicies.CatalogRead, policy => policy.RequireRole(
                AuthorizationRoles.CatalogReader,
                AuthorizationRoles.CatalogEditor,
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.CatalogWrite, policy => policy.RequireRole(
                AuthorizationRoles.CatalogEditor,
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.CatalogDelete, policy => policy.RequireRole(
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.CatalogFinanceWrite, policy => policy.RequireRole(
                AuthorizationRoles.CatalogEditor,
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.ProductRead, policy => policy.RequireRole(
                AuthorizationRoles.CatalogReader,
                AuthorizationRoles.CatalogEditor,
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.ProductWrite, policy => policy.RequireRole(
                AuthorizationRoles.CatalogEditor,
                AuthorizationRoles.CatalogAdmin))
            .AddPolicy(AuthorizationPolicies.ProductDelete, policy => policy.RequireRole(
                AuthorizationRoles.CatalogAdmin));

        services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
            options.Conventions.Add(new CatalogAuthorizationConvention()));

        return services;
    }

    public static void AddTourCoreJwtSecurity(
        this Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options,
        IConfiguration configuration)
    {
        var tokenUrl = configuration["Authentication:Swagger:TokenUrl"];
        if (Uri.TryCreate(tokenUrl, UriKind.Absolute, out var tokenEndpoint))
        {
            var oauthScheme = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Description = "Вход через TourCore Identity по логину и паролю.",
                Flows = new OpenApiOAuthFlows
                {
                    Password = new OpenApiOAuthFlow
                    {
                        TokenUrl = tokenEndpoint,
                        Scopes = new Dictionary<string, string>()
                    }
                },
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "TourCoreIdentity"
                }
            };
            options.AddSecurityDefinition("TourCoreIdentity", oauthScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [oauthScheme] = Array.Empty<string>()
            });
            return;
        }

        var scheme = new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "JWT access token: Bearer {token}",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = JwtBearerDefaults.AuthenticationScheme
            }
        };

        options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, scheme);
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            [scheme] = Array.Empty<string>()
        });
    }

    private sealed class CatalogAuthorizationConvention : IApplicationModelConvention
    {
        public void Apply(ApplicationModel application)
        {
            foreach (var controller in application.Controllers)
            {
                controller.Filters.Add(new AuthorizeFilter(
                    ControllerAuthorizationPolicySelector.ReadPolicy(
                        controller.ControllerType.Namespace)));

                foreach (var action in controller.Actions)
                {
                    var methods = action.ActionMethod
                        .GetCustomAttributes(true)
                        .OfType<Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute>()
                        .SelectMany(attribute => attribute.HttpMethods)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var mutationPolicy = ControllerAuthorizationPolicySelector.MutationPolicy(
                        controller.ControllerType.Namespace,
                        methods);
                    if (mutationPolicy is not null)
                        action.Filters.Add(new AuthorizeFilter(mutationPolicy));
                }
            }
        }
    }
}

internal static class ControllerAuthorizationPolicySelector
{
    private const string ProductNamespace = "TourCore.Admin.Api.Controllers.Tours";

    public static string ReadPolicy(string? controllerNamespace) =>
        IsProduct(controllerNamespace)
            ? AuthorizationPolicies.ProductRead
            : AuthorizationPolicies.CatalogRead;

    public static string? MutationPolicy(
        string? controllerNamespace,
        IReadOnlySet<string> methods)
    {
        var product = IsProduct(controllerNamespace);
        if (methods.Contains("DELETE"))
            return product
                ? AuthorizationPolicies.ProductDelete
                : AuthorizationPolicies.CatalogDelete;

        if (!methods.Overlaps(new[] { "POST", "PUT", "PATCH" }))
            return null;

        if (product)
            return AuthorizationPolicies.ProductWrite;

        return controllerNamespace?.Contains(
            ".Controllers.Finance",
            StringComparison.Ordinal) == true
            ? AuthorizationPolicies.CatalogFinanceWrite
            : AuthorizationPolicies.CatalogWrite;
    }

    private static bool IsProduct(string? controllerNamespace) =>
        controllerNamespace?.StartsWith(ProductNamespace, StringComparison.Ordinal) == true;
}

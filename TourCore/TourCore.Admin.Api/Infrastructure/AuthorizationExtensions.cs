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
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        const string searchScheme = "DevelopmentSearch";
        var section = configuration.GetSection(JwtAuthenticationOptions.SectionName);
        var allowSearch = environment.IsDevelopment() && section.GetValue<bool>("AllowDevelopmentSearch");
        services.AddOptions<JwtAuthenticationOptions>()
            .Bind(section)
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience),
                "Authentication:Jwt:Audience is required.")
            .Validate(settings => Uri.TryCreate(settings.Authority, UriKind.Absolute, out var uri) &&
                                  uri.Scheme == Uri.UriSchemeHttps,
                "Authentication:Jwt:Authority must be an HTTPS URL.")
            .Validate(settings => !allowSearch ||
                (settings.SigningKey.Length >= 32 && !string.IsNullOrWhiteSpace(settings.Issuer)),
                "Development Search requires an issuer and signing key.")
            .ValidateOnStart();

        var authentication = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtAuthenticationOptions>>((options, settingsAccessor) =>
            {
                var settings = settingsAccessor.Value;
                options.Authority = settings.Authority.TrimEnd('/');
                options.Audience = settings.Audience;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidTypes = ["at+jwt"],
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = "role"
                };
                if (allowSearch)
                    options.ForwardDefaultSelector = context => IsDevelopmentSearch(context) ? searchScheme : null;
            });

        if (allowSearch)
        {
            authentication.AddJwtBearer(searchScheme, options =>
            {
                var settings = section.Get<JwtAuthenticationOptions>()!;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = "role"
                };
                options.Events.OnTokenValidated = context =>
                {
                    if (!context.Principal!.HasClaim("aud", "TourCore.Search.Api") ||
                        !context.Principal.IsInRole(AuthorizationRoles.CatalogReader))
                        context.Fail("Development Search read access required.");
                    else if (context.Principal.Identity is ClaimsIdentity identity)
                    {
                        foreach (var role in identity.FindAll("role").Where(role => role.Value != AuthorizationRoles.CatalogReader).ToArray())
                            identity.RemoveClaim(role);
                    }

                    return Task.CompletedTask;
                };
            });
        }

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

    private static bool IsDevelopmentSearch(HttpContext context)
    {
        var header = context.Request.Headers.Authorization.ToString();
        if (!HttpMethods.IsGet(context.Request.Method) || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return false;

        var token = header[7..];
        var reader = new JwtSecurityTokenHandler();
        try
        {
            return reader.CanReadToken(token) && reader.ReadJwtToken(token).Header.Alg == SecurityAlgorithms.HmacSha256;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    public static void AddTourCoreJwtSecurity(
        this Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options,
        IConfiguration configuration)
    {
        var authority = configuration["Authentication:Jwt:Authority"]?.TrimEnd('/');
        if (Uri.TryCreate(authority, UriKind.Absolute, out var issuer))
        {
            var schemeId = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(issuer, "/connect/authorize"),
                        TokenUrl = new Uri(issuer, "/connect/token"),
                        Scopes = new Dictionary<string, string> { ["tourcore.admin"] = "TourCore Admin API" }
                    }
                },
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "TourCoreIdentity" }
            };
            options.AddSecurityDefinition("TourCoreIdentity", schemeId);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [schemeId] = ["tourcore.admin"] });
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

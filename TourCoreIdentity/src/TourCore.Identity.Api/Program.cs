using TourCore.Identity.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Account = TourCore.Identity.Infrastructure.Persistence.IdentityUser;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using TourCore.Identity.Api;
using TourCore.Identity.Api.Controllers;
using TourCore.Identity.Infrastructure.Persistence;
using TourCore.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddTravelCoreStructuredLogging();

builder.Services.AddIdentityPersistence(builder.Configuration);
builder.Services.AddTourCoreOpenIddict(
    builder.Configuration,
    builder.Environment);
if (builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("IdentityServer:EnablePasswordCompatibilityFlow"))
{
    builder.Services.AddIdentityTokenIssuer(builder.Configuration);
    builder.Services.AddScoped<IPasswordHasher<Account>, DevelopmentPasswordHasher>();
}

builder.Services.AddScoped<IdentityLogin>();
builder.Services.AddScoped<TourCore.Identity.Application.IPasswordService, PasswordService>();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
});
builder.Services.AddScoped<TourCore.Identity.Application.IAccountStore, AccountStore>();
builder.Services.AddScoped<TourCore.Identity.Application.AccountAdministration>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, ManagementAuthorization>();
builder.Services.AddAuthorization(ManagementAuthorization.Configure);
builder.Services.AddOptions<LoginRateLimitOptions>()
    .Bind(builder.Configuration.GetSection(LoginRateLimitOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        if (context.HttpContext.Request.Path.Equals("/connect/token"))
        {
            await context.HttpContext.Response.WriteAsJsonAsync(
                new OAuthError("temporarily_unavailable"),
                cancellationToken);
            return;
        }

        await context.HttpContext.Response.WriteAsJsonAsync(
            new IdentityApiErrorResponse(
                "too_many_requests",
                "Слишком много попыток входа. Повторите позже.",
                null,
                System.Diagnostics.Activity.Current?.TraceId.ToString()
                    ?? context.HttpContext.TraceIdentifier),
            cancellationToken);
    };
    options.AddPolicy("identity-login", httpContext =>
    {
        var settings = httpContext.RequestServices
            .GetRequiredService<IOptions<LoginRateLimitOptions>>().Value;
        var address = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var partitionKey = (address, httpContext.GetEndpoint()?.DisplayName);
        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = settings.PermitLimit,
            Window = TimeSpan.FromSeconds(settings.WindowSeconds),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});
builder.Services.AddControllersWithViews();
builder.Services.AddTravelCoreModelValidation((context, errors) =>
{
    if (context.Request.Path.Equals("/connect/token"))
        return new OAuthError("invalid_request");

    return new IdentityApiErrorResponse(
        "validation_error",
        "Ошибка валидации.",
        errors,
        context.GetTraceId());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Identity", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("/connect/authorize", UriKind.Relative),
                TokenUrl = new Uri("/connect/token", UriKind.Relative),
                Scopes = new Dictionary<string, string> { [ManagementAuthorization.Scope] = "Управление пользователями" }
            }
        }
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Id = "Identity", Type = ReferenceType.SecurityScheme }
        }] = [ManagementAuthorization.Scope]
    });
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TourCore Identity API",
        Version = "v1",
        Description = "TourCore Identity"
    });
});
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live", "ready"]);
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0 || allowedOrigins.Any(string.IsNullOrWhiteSpace))
    throw new InvalidOperationException("Cors:AllowedOrigins must contain at least one trusted origin.");
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();
if (args.Contains("--recover-local-admin", StringComparer.Ordinal))
{
    await IdentityBootstrap.RecoverLocalAdminAsync(app);
    return;
}

if (args.Contains("--bootstrap", StringComparer.Ordinal))
{
    await IdentityBootstrap.RunAsync(app, args.Contains("--initialize-management", StringComparer.Ordinal));
    return;
}

app.UseTravelCoreRequestLogging();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.OAuthClientId(ManagementAuthorization.Client);
        options.OAuthUsePkce();
        options.OAuthScopes(ManagementAuthorization.Scope);
    });
}

app.MapHealthChecks("/health/live", new()
{
    Predicate = registration => registration.Tags.Contains("live")
}).AllowAnonymous();
app.MapHealthChecks("/health/ready", new()
{
    Predicate = registration => registration.Tags.Contains("ready")
}).AllowAnonymous();
app.MapControllers();
app.Run();

public partial class Program;

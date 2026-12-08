using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using TourCore.Identity.Api;
using TourCore.Identity.Api.Controllers;
using TourCore.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddTravelCoreStructuredLogging();

builder.Services.AddIdentityTokenIssuer(builder.Configuration);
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
        var partitionKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = settings.PermitLimit,
            Window = TimeSpan.FromSeconds(settings.WindowSeconds),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});
builder.Services.AddControllers();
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
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TourCore Identity API",
        Version = "v1",
        Description = "Local identity provider for TourCore development and the first vertical slice."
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
app.UseTravelCoreRequestLogging();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseCors();
app.UseRateLimiter();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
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

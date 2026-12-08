using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using TourCore.Search.Api;
using TourCore.Search.Application;
using TourCore.Search.Infrastructure.Http;
using TourCore.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddSearchObservability();
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
builder.Services.AddTravelCoreModelValidation((context, errors) =>
    new TourCore.Search.Contracts.SearchErrorResponse
    {
        Code = "validation_error",
        Message = "Ошибка валидации.",
        Details = errors,
        TraceId = context.GetTraceId()
    });
builder.Services.AddScoped<TourSearchService>();
builder.Services.AddSearchHttpInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddOptions<SearchRateLimitOptions>()
    .Bind(builder.Configuration.GetSection(SearchRateLimitOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers["Retry-After"] =
                Math.Ceiling(retryAfter.TotalSeconds).ToString(System.Globalization.CultureInfo.InvariantCulture);

        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(
            new TourCore.Search.Contracts.SearchErrorResponse
            {
                Code = "too_many_requests",
                Message = "Слишком много запросов. Повторите позже.",
                TraceId = System.Diagnostics.Activity.Current?.TraceId.ToString()
                    ?? context.HttpContext.TraceIdentifier
            },
            cancellationToken);
    };
    options.AddPolicy(SearchRateLimitPolicies.Search, httpContext =>
        SearchRateLimitPartition.Create(
            httpContext,
            settings => settings.SearchPermitLimit));
    options.AddPolicy(SearchRateLimitPolicies.Filters, httpContext =>
        SearchRateLimitPartition.Create(
            httpContext,
            settings => settings.FiltersPermitLimit));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "TourCore Search API", Version = "v1" });
    options.CustomSchemaIds(type => type.FullName?.Replace('+', '.') ?? type.Name);
    foreach (var name in new[] { Assembly.GetExecutingAssembly().GetName().Name, "TourCore.Search.Contracts", "TourCore.Search.Application" })
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"{name}.xml");
        if (File.Exists(path)) options.IncludeXmlComments(path);
    }
});

var app = builder.Build();
app.UseTravelCoreRequestLogging();
app.UseMiddleware<SearchExceptionMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.MapSearchHealthChecks();
app.MapControllers();
app.Run();

public partial class Program;

internal static class SearchRateLimitPartition
{
    public static RateLimitPartition<string> Create(
        HttpContext context,
        Func<SearchRateLimitOptions, int> permitLimit)
    {
        var settings = context.RequestServices
            .GetRequiredService<IOptions<SearchRateLimitOptions>>().Value;
        var partitionKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ =>
            new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit(settings),
                Window = TimeSpan.FromSeconds(settings.WindowSeconds),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    }
}

using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace TourCore.Search.Api;

internal static class ObservabilityExtensions
{
    public static WebApplicationBuilder AddSearchObservability(this WebApplicationBuilder builder)
    {
        const string serviceName = "TourCore.Search.Api";
        builder.Logging.ClearProviders();
        builder.Logging.Configure(options => options.ActivityTrackingOptions = ActivityTrackingOptions.TraceId | ActivityTrackingOptions.SpanId | ActivityTrackingOptions.ParentId);
        builder.Logging.AddJsonConsole(options => { options.IncludeScopes = true; options.UseUtcTimestamp = true; options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ"; });
        var endpointValue = builder.Configuration["OpenTelemetry:OtlpEndpoint"];
        builder.Logging.AddOpenTelemetry(options => { options.IncludeFormattedMessage = true; options.IncludeScopes = true; if (Uri.TryCreate(endpointValue, UriKind.Absolute, out var endpoint)) options.AddOtlpExporter(exporter => exporter.Endpoint = endpoint); });
        var telemetry = builder.Services.AddOpenTelemetry().ConfigureResource(resource => resource.AddService(serviceName));
        telemetry.WithTracing(tracing => { tracing.AddAspNetCoreInstrumentation(options => options.Filter = context => !context.Request.Path.StartsWithSegments("/health")).AddHttpClientInstrumentation(); if (Uri.TryCreate(endpointValue, UriKind.Absolute, out var endpoint)) tracing.AddOtlpExporter(exporter => exporter.Endpoint = endpoint); });
        telemetry.WithMetrics(metrics => { metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddRuntimeInstrumentation(); if (Uri.TryCreate(endpointValue, UriKind.Absolute, out var endpoint)) metrics.AddOtlpExporter(exporter => exporter.Endpoint = endpoint); });
        builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"]).AddCheck<DownstreamReadinessHealthCheck>("dependencies", tags: ["ready"]);
        return builder;
    }

    public static WebApplication MapSearchHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = item => item.Tags.Contains("live"), ResponseWriter = Write }).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = item => item.Tags.Contains("ready"), ResponseWriter = Write }).AllowAnonymous();
        return app;
    }

    private static Task Write(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new { status = report.Status.ToString(), durationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2), checks = report.Entries.Select(x => new { name = x.Key, status = x.Value.Status.ToString(), description = x.Value.Description }) }));
    }
}

internal sealed class DownstreamReadinessHealthCheck(IHttpClientFactory clients) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            using var core = await clients.CreateClient("TourCore").GetAsync("/health/live", ct);
            using var pricing = await clients.CreateClient("Pricing").GetAsync("/health/live", ct);
            return core.IsSuccessStatusCode && pricing.IsSuccessStatusCode ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy($"TourCore={(int)core.StatusCode}, Pricing={(int)pricing.StatusCode}");
        }
        catch (Exception exception) { return HealthCheckResult.Unhealthy("TourCore or Pricing is unavailable.", exception); }
    }
}

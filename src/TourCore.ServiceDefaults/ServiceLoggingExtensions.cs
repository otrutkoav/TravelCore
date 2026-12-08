using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace TourCore.ServiceDefaults;

public static class ServiceLoggingExtensions
{
    public static ILoggingBuilder AddTravelCoreStructuredLogging(
        this ILoggingBuilder logging)
    {
        logging.ClearProviders();
        logging.Configure(options =>
            options.ActivityTrackingOptions = ActivityTrackingOptions.TraceId |
                                              ActivityTrackingOptions.SpanId |
                                              ActivityTrackingOptions.ParentId |
                                              ActivityTrackingOptions.Tags |
                                              ActivityTrackingOptions.Baggage);
        logging.AddJsonConsole(options =>
        {
            options.IncludeScopes = true;
            options.UseUtcTimestamp = true;
            options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
        });
        return logging;
    }

    public static IApplicationBuilder UseTravelCoreRequestLogging(
        this IApplicationBuilder app) =>
        app.UseMiddleware<TravelCoreRequestLoggingMiddleware>();
}

public sealed class TravelCoreRequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TravelCoreRequestLoggingMiddleware> _logger;

    public TravelCoreRequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<TravelCoreRequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        context.Response.Headers["X-Trace-Id"] = traceId;

        using (_logger.BeginScope(new Dictionary<string, object>
               {
                   ["TraceId"] = traceId,
                   ["RequestId"] = context.TraceIdentifier
               }))
        {
            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                _logger.Log(
                    GetLogLevel(context.Response.StatusCode),
                    "HTTP {Method} {Path} completed with {StatusCode} in {ElapsedMilliseconds} ms",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.Response.StatusCode,
                    stopwatch.Elapsed.TotalMilliseconds);
            }
        }
    }

    private static LogLevel GetLogLevel(int statusCode) =>
        statusCode >= StatusCodes.Status500InternalServerError
            ? LogLevel.Error
            : statusCode >= StatusCodes.Status400BadRequest
                ? LogLevel.Warning
                : LogLevel.Information;
}

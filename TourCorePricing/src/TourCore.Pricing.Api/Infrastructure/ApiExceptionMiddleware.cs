using TourCore.Pricing.Application.Common;
using TourCore.Pricing.Contracts.Common;
using TourCore.Pricing.Domain.Common;

namespace TourCore.Pricing.Api.Infrastructure;

internal sealed class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The browser closed or replaced the request. There is no client left to send an error to.
            _logger.LogDebug("Request {Method} {Path} was cancelled by the client.", context.Request.Method, context.Request.Path);
        }
        catch (Exception exception)
        {
            var (statusCode, response) = exception switch
            {
                DomainException domainException => (StatusCodes.Status400BadRequest, Error(context, "domain_error", domainException.Message)),
                ValidationException validationException => (StatusCodes.Status400BadRequest, Error(context, validationException.Code, validationException.Message, validationException.Errors)),
                NotFoundException notFoundException => (StatusCodes.Status404NotFound, Error(context, notFoundException.Code, notFoundException.Message)),
                SupplierChangeConflictException conflict => (StatusCodes.Status409Conflict, Error(context, conflict.Code, conflict.Message)),
                SupplierUnavailableException unavailable => (StatusCodes.Status503ServiceUnavailable, Error(context, unavailable.Code, unavailable.Message)),
                _ => (StatusCodes.Status500InternalServerError, Error(context, "internal_error", "Внутренняя ошибка сервера."))
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}.", context.Request.Method, context.Request.Path);

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }

    private static PricingApiErrorDto Error(
        HttpContext context,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? details = null) =>
        new()
        {
            Code = code,
            Message = message,
            Details = details,
            TraceId = System.Diagnostics.Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier
        };
}

using TourCore.Identity.Application;
using TourCore.ServiceDefaults;

namespace TourCore.Identity.Api;

internal sealed class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(
        RequestDelegate next,
        ILogger<ApiExceptionMiddleware> logger)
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
            _logger.LogDebug(
                "Request {Method} {Path} was cancelled by the client.",
                context.Request.Method,
                context.Request.Path);
        }
        catch (AccountException exception) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = exception.Failure switch
            {
                AccountFailure.Missing => StatusCodes.Status404NotFound,
                AccountFailure.Conflict => StatusCodes.Status409Conflict,
                AccountFailure.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest
            };
            await context.Response.WriteAsJsonAsync(new IdentityApiErrorResponse(
                exception.Code, exception.Message, exception.Details, context.GetTraceId()), context.RequestAborted);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception while processing {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new IdentityApiErrorResponse(
                    "internal_error",
                    "Внутренняя ошибка сервера.",
                    null,
                    System.Diagnostics.Activity.Current?.TraceId.ToString()
                        ?? context.TraceIdentifier));
            }
        }
    }
}


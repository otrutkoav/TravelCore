using System.Net;
using TourCore.Search.Application;
using TourCore.Search.Contracts;

namespace TourCore.Search.Api;

internal sealed class SearchExceptionMiddleware(RequestDelegate next, ILogger<SearchExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug(
                "Request {Method} {Path} was cancelled by the client.",
                context.Request.Method,
                context.Request.Path);
        }
        catch (SearchValidationException exception)
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status400BadRequest,
                new SearchErrorResponse
                {
                    Code = "search_validation_failed",
                    Message = "Параметры поиска заполнены неверно.",
                    Details = exception.Errors
                });
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(
                exception,
                "Downstream service failed for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
            await WriteDependencyErrorAsync(context);
        }
        catch (TaskCanceledException exception)
        {
            logger.LogWarning(
                exception,
                "Downstream service timed out for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
            await WriteDependencyErrorAsync(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled search error for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                new SearchErrorResponse
                {
                    Code = "internal_error",
                    Message = "Внутренняя ошибка сервиса поиска."
                });
        }
    }

    private static Task WriteDependencyErrorAsync(HttpContext context)
    {
        return WriteErrorAsync(
            context,
            StatusCodes.Status503ServiceUnavailable,
            new SearchErrorResponse
            {
                Code = "search_dependency_unavailable",
                Message = "Один из сервисов поиска временно недоступен."
            });
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        SearchErrorResponse response)
    {
        if (context.Response.HasStarted)
            return;

        response.TraceId = System.Diagnostics.Activity.Current?.TraceId.ToString()
            ?? context.TraceIdentifier;
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}

using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

namespace TourCore.ServiceDefaults;

public static class ApiValidationExtensions
{
    public static IServiceCollection AddTravelCoreModelValidation(
        this IServiceCollection services,
        Func<HttpContext, IReadOnlyDictionary<string, string[]>, object> responseFactory)
    {
        ArgumentNullException.ThrowIfNull(responseFactory);
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = actionContext =>
                new BadRequestObjectResult(responseFactory(
                    actionContext.HttpContext,
                    CreateValidationDetails(actionContext.ModelState)));
        });
        return services;
    }

    public static string GetTraceId(this HttpContext context) =>
        Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

    public static IReadOnlyDictionary<string, string[]> CreateValidationDetails(
        ModelStateDictionary modelState) =>
        modelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => string.IsNullOrWhiteSpace(entry.Key) ? "Request" : entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "Некорректный формат значения."
                        : error.ErrorMessage)
                    .Distinct(StringComparer.Ordinal)
                    .ToArray(),
                StringComparer.Ordinal);
}

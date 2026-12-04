using TourCore.Api.Errors;

namespace TourCore.Admin.Api.Infrastructure;

internal static class ApiStatusCodeExtensions
{
    public static IApplicationBuilder UseTourCoreApiStatusCodes(this IApplicationBuilder app)
    {
        return app.UseStatusCodePages(async statusContext =>
        {
            var context = statusContext.HttpContext;
            var response = context.Response.StatusCode switch
            {
                StatusCodes.Status401Unauthorized => Create(context, "unauthorized", "Требуется аутентификация."),
                StatusCodes.Status403Forbidden => Create(context, "forbidden", "Недостаточно прав для операции."),
                _ => null
            };

            if (response is not null)
                await context.Response.WriteAsJsonAsync(response);
        });
    }

    private static ApiErrorResponse Create(HttpContext context, string code, string message)
    {
        return new ApiErrorResponse
        {
            Code = code,
            Message = message,
            TraceId = System.Diagnostics.Activity.Current?.TraceId.ToString()
                ?? context.TraceIdentifier
        };
    }
}

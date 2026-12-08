using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.ServiceDefaults;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class TravelCoreRequestLoggingMiddlewareTests
{
    [TestMethod]
    public async Task Adds_trace_id_response_header()
    {
        var context = new DefaultHttpContext();
        var middleware = new TravelCoreRequestLoggingMiddleware(
            _ => Task.CompletedTask,
            NullLogger<TravelCoreRequestLoggingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.AreEqual(
            context.TraceIdentifier,
            context.Response.Headers["X-Trace-Id"].ToString());
    }

    [TestMethod]
    public async Task Preserves_status_set_by_inner_pipeline()
    {
        var context = new DefaultHttpContext();
        var middleware = new TravelCoreRequestLoggingMiddleware(
            currentContext =>
            {
                currentContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return Task.CompletedTask;
            },
            NullLogger<TravelCoreRequestLoggingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.AreEqual(
            StatusCodes.Status503ServiceUnavailable,
            context.Response.StatusCode);
    }
}

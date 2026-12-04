using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TourCore.Identity.Api.Tests;

[TestClass]
public sealed class ApiExceptionMiddlewareTests
{
    [TestMethod]
    public async Task ClientCancellation_DoesNotProduceServerErrorResponse()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var context = CreateContext();
        context.RequestAborted = cancellation.Token;
        var middleware = new ApiExceptionMiddleware(
            _ => throw new OperationCanceledException(cancellation.Token),
            NullLogger<ApiExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.AreEqual(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.AreEqual(0, context.Response.Body.Length);
    }

    [TestMethod]
    public async Task UnexpectedException_ReturnsStableInternalError()
    {
        var context = CreateContext();
        var middleware = new ApiExceptionMiddleware(
            _ => throw new InvalidOperationException("sensitive details"),
            NullLogger<ApiExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.AreEqual(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.AreEqual("internal_error", document.RootElement.GetProperty("Code").GetString());
        Assert.IsTrue(document.RootElement.TryGetProperty("TraceId", out _));
        Assert.IsFalse(document.RootElement.ToString().Contains("sensitive details", StringComparison.Ordinal));
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }
}

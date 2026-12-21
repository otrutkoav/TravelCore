using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Application.Common;
using TourCore.Pricing.Infrastructure.Http;

namespace TourCore.Pricing.Api.Tests;

[TestClass]
public sealed class SupplierCatalogClientTests
{
    [TestMethod]
    [DataRow(HttpStatusCode.OK, """{"id":7,"roleCodes":["Supplier"],"isDisabled":false}""", SupplierStatus.Active)]
    [DataRow(HttpStatusCode.OK, """{"id":7,"roleCodes":["Supplier"],"isDisabled":true}""", SupplierStatus.Archived)]
    [DataRow(HttpStatusCode.OK, """{"id":7,"roleCodes":["Agent"],"isDisabled":false}""", SupplierStatus.NotSupplier)]
    [DataRow(HttpStatusCode.NotFound, """{"code":"partner_not_found"}""", SupplierStatus.Missing)]
    public async Task Resolves_partner_status(HttpStatusCode code, string body, SupplierStatus expected)
    {
        Assert.AreEqual(expected, await LookupAsync(code, body));
    }

    [TestMethod]
    [DataRow(HttpStatusCode.OK, """{"id":8,"roleCodes":["Supplier"],"isDisabled":false}""")]
    [DataRow(HttpStatusCode.OK, """{"id":7}""")]
    [DataRow(HttpStatusCode.NotFound, "{}")]
    [DataRow(HttpStatusCode.ServiceUnavailable, "")]
    public async Task Rejects_unexpected_catalog_response(HttpStatusCode code, string body)
    {
        await Assert.ThrowsExceptionAsync<SupplierUnavailableException>(() => LookupAsync(code, body));
    }

    private static async Task<SupplierStatus> LookupAsync(HttpStatusCode code, string body)
    {
        using var http = new HttpClient(new Handler(code, body)) { BaseAddress = new Uri("https://admin.test/") };
        var client = new SupplierCatalogClient(http, new Uri("https://identity.test/connect/token"), "test");
        return await client.GetStatusAsync(7, CancellationToken.None);
    }

    private sealed class Handler(HttpStatusCode code, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Post)
            {
                Assert.AreEqual("https://identity.test/connect/token", request.RequestUri!.AbsoluteUri);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"access_token":"test"}""")
                });
            }

            Assert.AreEqual(HttpMethod.Get, request.Method);
            Assert.AreEqual("https://admin.test/api/v1/services/partners/7", request.RequestUri!.AbsoluteUri);
            Assert.AreEqual("Bearer test", request.Headers.Authorization?.ToString());
            return Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(body) });
        }
    }
}

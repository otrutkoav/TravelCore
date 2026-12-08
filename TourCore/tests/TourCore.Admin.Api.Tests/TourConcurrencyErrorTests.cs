using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Api.Errors;
using TourCore.Application.Common.Exceptions;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class TourConcurrencyErrorTests
{
    [TestMethod]
    public void Tour_revision_conflict_has_stable_http_contract()
    {
        var mapping = ApiExceptionMapper.Map(
            new ConflictException("Тур изменён.", "tour_revision_conflict"));

        Assert.AreEqual(HttpStatusCode.Conflict, mapping.StatusCode);
        Assert.AreEqual("tour_revision_conflict", mapping.Response.Code);
    }
}

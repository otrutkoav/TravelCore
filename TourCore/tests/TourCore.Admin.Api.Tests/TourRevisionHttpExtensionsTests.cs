using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers.Tours;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class TourRevisionHttpExtensionsTests
{
    [TestMethod]
    public void Successful_mutation_returns_next_tour_revision_header()
    {
        var controller = new TestController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        controller.SetNextTourRevision(41);

        Assert.AreEqual("42", controller.Response.Headers["X-Tour-Revision"].ToString());
    }

    private sealed class TestController : ControllerBase { }
}

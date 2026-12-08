using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Search.Infrastructure.Http;

namespace TourCore.Search.Tests;

[TestClass]
public sealed class SearchServicesOptionsTests
{
    [TestMethod]
    public void Default_timeout_is_bounded()
    {
        var options = new SearchServicesOptions();

        Assert.AreEqual(30, options.TimeoutSeconds);
        Assert.IsTrue(options.TimeoutSeconds is >= 1 and <= 300);
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Contracts.Geography.Cities;
using TourCore.Contracts.Geography.Countries;
using TourCore.Contracts.Geography.Regions;
using TourCore.Contracts.Geography.Resorts;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class GeographyRequestMappingsTests
{
    [TestMethod]
    public void Update_requests_map_route_id_and_revision()
    {
        var country = new UpdateCountryRequest { Revision = 2 }.ToCommand(11);
        var region = new UpdateRegionRequest { Revision = 3 }.ToCommand(12);
        var city = new UpdateCityRequest { Revision = 4 }.ToCommand(13);
        var resort = new UpdateResortRequest { Revision = 5 }.ToCommand(14);

        Assert.AreEqual((11, 2L), (country.Id, country.ExpectedRevision));
        Assert.AreEqual((12, 3L), (region.Id, region.ExpectedRevision));
        Assert.AreEqual((13, 4L), (city.Id, city.ExpectedRevision));
        Assert.AreEqual((14, 5L), (resort.Id, resort.ExpectedRevision));
    }
}

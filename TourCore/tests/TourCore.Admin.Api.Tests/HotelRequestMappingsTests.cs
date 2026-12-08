using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers.Hotels;
using TourCore.Contracts.Hotels.Hotels;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class HotelRequestMappingsTests
{
    [TestMethod]
    public void Update_maps_route_id_and_expected_revision()
    {
        var request = new UpdateHotelRequest
        {
            Revision = 7,
            CountryId = 1,
            CityId = 2,
            Name = "Отель",
            Stars = "5",
            Code = "HOTEL"
        };

        var command = request.ToCommand(42);

        Assert.AreEqual(42, command.Id);
        Assert.AreEqual(7, command.ExpectedRevision);
        Assert.AreEqual(request.Name, command.Name);
        Assert.AreEqual(request.Code, command.Code);
    }
}

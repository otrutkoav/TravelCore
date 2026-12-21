using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Excursions.Commands;
using TourCore.Application.Services.Excursions.Validators;

namespace TourCore.Catalog.UnitTests;

[TestClass]
public sealed class ExcursionTests
{
    [TestMethod]
    public void Simple_excursion_defaults_to_no_transport_and_allows_unknown_time()
    {
        var command = new CreateExcursionCommand { Name = "Walk", CityId = 1 };
        var details = new ExcursionCommandValidator().Validate(command);
        Assert.IsTrue(details.AllowsWithoutTransport);
        Assert.IsNull(details.TimeFrom);
        Assert.AreEqual(0, details.StartHotelIds.Length);
    }

    [TestMethod]
    public void At_least_one_mode_and_a_complete_time_interval_are_required()
    {
        var command = new CreateExcursionCommand
        {
            Name = "Walk", CityId = 1, AllowsWithoutTransport = false, TimeTo = new TimeOnly(10, 0)
        };
        var error = Assert.ThrowsExactly<ValidationException>(() => new ExcursionCommandValidator().Validate(command));
        Assert.IsTrue(error.Errors.ContainsKey("TransportIds"));
        Assert.IsTrue(error.Errors.ContainsKey("EndDayOffset"));
    }
}

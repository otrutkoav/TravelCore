using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Search.Application;
using TourCore.Search.Contracts;

namespace TourCore.Search.Tests;

[TestClass]
public sealed class SearchRequestValidatorTests
{
    [TestMethod]
    public void Rejects_oversized_id_filters()
    {
        var request = ValidRequest();
        request = new TourSearchRequest
        {
            Departure = request.Departure,
            Destination = request.Destination,
            StartDates = request.StartDates,
            DurationsInNights = request.DurationsInNights,
            Tourists = request.Tourists,
            TourIds = Enumerable.Range(1, 101).ToArray()
        };

        var exception = Assert.ThrowsException<SearchValidationException>(() =>
            TourSearchValidator.Validate(request));

        Assert.IsTrue(exception.Errors.ContainsKey("TourIds"));
    }

    [TestMethod]
    public void Rejects_oversized_filter_country_list()
    {
        var exception = Assert.ThrowsException<SearchValidationException>(() =>
            SearchFilterRequestValidator.Validate(Enumerable.Range(1, 21).ToArray()));

        Assert.IsTrue(exception.Errors.ContainsKey("countryIds"));
    }

    private static TourSearchRequest ValidRequest() => new()
    {
        Departure = new DepartureFilter { CityIds = [1] },
        Destination = new DestinationFilter
        {
            Countries = [new DestinationCountryFilter { CountryId = 1 }]
        },
        StartDates = [new DateOnly(2026, 12, 15)],
        DurationsInNights = [7],
        Tourists = new TouristParty { Adults = 2 }
    };
}

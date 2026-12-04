using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Search.Application;
using TourCore.Search.Contracts;

namespace TourCore.Search.Tests;

[TestClass]
public sealed class TourSearchServiceTests
{
    [TestMethod]
    public async Task Search_builds_offer_when_one_destination_country_has_all_cities_and_another_has_specific_cities()
    {
        var service = new TourSearchService(new FakeGateway());
        var result = await service.SearchAsync(new TourSearchRequest
        {
            Departure = new DepartureFilter { CityIds = [1] },
            Destination = new DestinationFilter
            {
                Countries =
                [
                    new DestinationCountryFilter { CountryId = 1, CityIds = [999] },
                    new DestinationCountryFilter { CountryId = 2, CityIds = [] }
                ]
            },
            StartDates = [new DateOnly(2026, 11, 27)], DurationsInNights = [3],
            Tourists = new TouristParty { Adults = 2, Children = [new ChildTourist { Age = 7 }] }
        }, CancellationToken.None);

        Assert.AreEqual(1, result.TotalCount);
        var offer = result.Items.Single();
        Assert.AreEqual(1300m, offer.Price.Amount);
        Assert.AreEqual("Турция", offer.Destination.Country.Name);
        Assert.AreEqual("Россия", offer.Services[0].Flight!.Segments[0].Departure.Country.Name);
        Assert.AreEqual("Турция", offer.Services[1].Hotel!.Country.Name);
        Assert.AreEqual("Анталья", offer.Services[2].Flight!.Segments[0].Departure.City.Name);
    }

    private sealed class FakeGateway : ISearchDataGateway
    {
        public Task<SearchFiltersSnapshot> LoadFiltersAsync(int[] countryIds, CancellationToken ct)
            => Task.FromResult(new SearchFiltersSnapshot([], [], [], [], []));
        public Task<IReadOnlyList<TourSnapshot>> LoadToursAsync(int[] tourIds, int[] tourTypeIds, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<TourSnapshot>>([new TourSnapshot(100000000, "Москва — Анталья", 3, 1, 1,
                new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), [], [new NamedSnapshot(1, "Пляжный")],
                [FlightService(10, 1, 1), HotelService(), FlightService(30, 2, 2)])]);
        private static TourServiceSnapshot FlightService(int id, int order, int charterId) => new(id, 1, 1, order == 1 ? "Туда" : "Обратно", order, false, false,
            [new FlightGroupSnapshot(id, 1, 1, [new FlightTemplateSnapshot(id, 1, order == 1 ? [1] : [2], order == 1 ? [2] : [1], [charterId])])], []);
        private static TourServiceSnapshot HotelService() => new(20, 3, 1, "Проживание", 2, false, false, [],
            [new HotelGroupSnapshot(20, 1, 1, [new HotelTemplateSnapshot(20, 1, 2, [2], [3], [5])])]);
        public Task<HotelSnapshot?> GetHotelAsync(int id, CancellationToken ct) => Task.FromResult<HotelSnapshot?>(new(5, 2, 2, "HOT", "Отель"));
        public Task<CharterSnapshot?> GetCharterAsync(int id, CancellationToken ct) => Task.FromResult<CharterSnapshot?>(id == 1
            ? new(1, 1, 2, "VKO", "AYT", "TC", "TC01") : new(2, 2, 1, "AYT", "VKO", "TC", "TC02"));
        public Task<NamedSnapshot?> GetCountryAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(id, id == 1 ? "Россия" : "Турция"));
        public Task<NamedSnapshot?> GetCityAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(id, id == 1 ? "Москва" : "Анталья", CountryId: id));
        public Task<NamedSnapshot?> GetAirportByCodeAsync(string code, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(1, code, code));
        public Task<NamedSnapshot?> GetAirlineByCodeAsync(string code, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(1, "TourCore Airlines", code));
        public Task<NamedSnapshot?> GetCurrencyAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(1, "Рубль", "RUB"));
        public Task<NamedSnapshot?> GetRoomTypeAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(id, "Стандарт"));
        public Task<NamedSnapshot?> GetRoomCategoryAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(new(id, "Двухместный"));
        public Task<NamedSnapshot?> GetAccommodationTypeAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(null);
        public Task<NamedSnapshot?> GetMealTypeAsync(int id, CancellationToken ct) => Task.FromResult<NamedSnapshot?>(null);
        public Task<CalculatedPrice?> CalculateFlightAsync(int packageId, int charterId, DateOnly date, IReadOnlyCollection<int> ages, CancellationToken ct)
            => Task.FromResult<CalculatedPrice?>(new(ages.Count * 100m, 1));
        public Task<CalculatedPrice?> CalculateHotelAsync(int packageId, int hotelId, DateOnly checkIn, int nights, IReadOnlyCollection<int> ages, CancellationToken ct)
            => Task.FromResult<CalculatedPrice?>(new(700m, 1, 1, 1, 1));
    }
}

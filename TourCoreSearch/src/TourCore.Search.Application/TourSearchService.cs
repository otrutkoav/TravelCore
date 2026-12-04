using System.Security.Cryptography;
using System.Text;
using TourCore.Search.Contracts;

namespace TourCore.Search.Application;

public sealed class TourSearchService(ISearchDataGateway gateway)
{
    private static readonly HashSet<int> RouteServiceTypes = [1, 14, 15];

    public async Task<TourSearchResponse> SearchAsync(TourSearchRequest request, CancellationToken ct)
    {
        TourSearchValidator.Validate(request);
        var tours = await gateway.LoadToursAsync(request.TourIds.Distinct().ToArray(), request.TourTypeIds.Distinct().ToArray(), ct);
        var ages = Enumerable.Repeat(18, request.Tourists.Adults).Concat(request.Tourists.Children.Select(x => x.Age)).ToArray();
        var offers = new List<SearchOffer>();

        foreach (var tour in tours.Where(x => x.Status == 3))
        foreach (var startDate in request.StartDates.Distinct().Order())
        foreach (var nights in request.DurationsInNights.Distinct().Order())
        {
            ct.ThrowIfCancellationRequested();
            if (!AvailableOn(tour, startDate)) continue;
            foreach (var offer in await BuildOffersAsync(tour, startDate, nights, ages, request, ct)) offers.Add(offer);
        }

        var ordered = offers.OrderBy(x => x.Price.Amount).ThenBy(x => x.StartDate).ThenBy(x => x.Tour.Name)
            .ThenBy(x => x.OfferId, StringComparer.Ordinal).ToArray();
        return new TourSearchResponse
        {
            Items = ordered.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToArray(),
            Page = request.Page, PageSize = request.PageSize, TotalCount = ordered.Length
        };
    }

    private async Task<IReadOnlyList<SearchOffer>> BuildOffersAsync(TourSnapshot tour, DateOnly startDate, int nights,
        int[] ages, TourSearchRequest request, CancellationToken ct)
    {
        var routeServices = tour.Services.Where(x => RouteServiceTypes.Contains(x.ServiceTypeId) && !x.IsOptional).ToArray();
        var unsupported = tour.Services.Any(x => !x.IsOptional && x.ServiceTypeId is not 1 and not 3);
        if (unsupported) return [];
        if (routeServices.Length == 0 && !request.Departure.IncludeToursWithoutRouteServices) return [];
        if (routeServices.Length > 0 && request.Departure.CityIds.Length == 0) return [];

        var results = new List<SearchOffer>();
        foreach (var hotelService in tour.Services.Where(x => x.ServiceTypeId == 3 && !x.IsOptional))
        foreach (var group in hotelService.Hotels.OrderByDescending(x => x.Priority).ThenBy(x => x.OrderIndex))
        foreach (var template in group.Hotels.OrderBy(x => x.OrderIndex).Where(x => x.DurationsInNights.Contains(nights)))
        foreach (var hotelId in template.HotelIds)
        {
            var hotel = await gateway.GetHotelAsync(hotelId, ct);
            if (hotel is null) continue;
            var destination = request.Destination.Countries.FirstOrDefault(x => x.CountryId == hotel.CountryId);
            if (destination is null) continue;
            if (destination.CityIds.Length > 0 && !destination.CityIds.Contains(hotel.CityId)) continue;
            if (!template.CityIds.Contains(hotel.CityId)) continue;
            if (!hotelService.PricePackageId.HasValue) continue;
            var hotelPrice = await gateway.CalculateHotelAsync(hotelService.PricePackageId.Value, hotel.Id, startDate, nights, ages, ct);
            if (hotelPrice is null) continue;

            foreach (var departureCityId in routeServices.Length == 0 ? [0] : request.Departure.CityIds)
            {
                var calculatedServices = new List<SearchService>();
                var hotelResult = await CreateHotelServiceAsync(hotelService, hotel, hotelPrice, startDate, nights, ct);
                calculatedServices.Add(hotelResult);
                var routeOk = true;
                var flightServices = routeServices.Where(x => x.ServiceTypeId == 1).OrderBy(x => x.OrderIndex).ToArray();
                if (routeServices.Any(x => x.ServiceTypeId != 1) || (flightServices.Length != 0 && flightServices.Length != 2)) routeOk = false;
                if (flightServices.Length == 2)
                {
                    var outbound = await CalculateFlightServiceAsync(flightServices[0], departureCityId, hotel.CityId, startDate, ages, ct);
                    var inbound = await CalculateFlightServiceAsync(flightServices[1], hotel.CityId, departureCityId, startDate.AddDays(nights), ages, ct);
                    if (outbound is null || inbound is null) routeOk = false;
                    else { calculatedServices.Add(outbound); calculatedServices.Add(inbound); }
                }
                if (!routeOk) continue;
                calculatedServices = calculatedServices.OrderBy(x => tour.Services.Single(s => s.Id == x.TourServiceId).OrderIndex).ToList();
                if (calculatedServices.Any(x => x.Price.CurrencyId != tour.CurrencyId)) continue;
                var country = await gateway.GetCountryAsync(hotel.CountryId, ct);
                var city = await gateway.GetCityAsync(hotel.CityId, ct);
                var currency = await gateway.GetCurrencyAsync(tour.CurrencyId, ct);
                if (country is null || city is null) continue;
                var total = calculatedServices.Sum(x => x.Price.Amount);
                var signature = $"{tour.Id}|{startDate:yyyyMMdd}|{nights}|{departureCityId}|{hotel.Id}|{string.Join(',', calculatedServices.Select(x => x.TourServiceId + ":" + x.Price.Amount))}";
                results.Add(new SearchOffer
                {
                    OfferId = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(signature)))[..24].ToLowerInvariant(),
                    Tour = new SearchTour { Id = tour.Id, Name = tour.Name, Types = tour.Types.Select(ToReference).ToArray() },
                    StartDate = startDate, EndDate = startDate.AddDays(nights), Nights = nights,
                    Tourists = new TouristSummary { Adults = request.Tourists.Adults, Children = request.Tourists.Children.Select(x => new ChildSummary { Age = x.Age, Category = x.Age < 2 ? "Infant" : "Child" }).ToArray() },
                    Destination = new SearchDestination { Country = ToReference(country), City = ToReference(city) },
                    Price = Money(total, tour.CurrencyId, currency), Services = calculatedServices.ToArray()
                });
            }
        }
        return results;
    }

    private async Task<SearchService?> CalculateFlightServiceAsync(TourServiceSnapshot service, int from, int to,
        DateOnly date, int[] ages, CancellationToken ct)
    {
        if (!service.PricePackageId.HasValue) return null;
        foreach (var group in service.Flights.OrderByDescending(x => x.Priority).ThenBy(x => x.OrderIndex))
        {
            var segments = new List<(CharterSnapshot Charter, CalculatedPrice Price)>();
            var expectedFrom = from;
            var ok = true;
            foreach (var template in group.Flights.OrderBy(x => x.OrderIndex))
            {
                (CharterSnapshot Charter, CalculatedPrice Price)? match = null;
                foreach (var charterId in template.CharterIds)
                {
                    var charter = await gateway.GetCharterAsync(charterId, ct);
                    if (charter is null || charter.DepartureCityId != expectedFrom) continue;
                    if (template.DepartureCityIds.Length > 0 && !template.DepartureCityIds.Contains(charter.DepartureCityId)) continue;
                    if (template.ArrivalCityIds.Length > 0 && !template.ArrivalCityIds.Contains(charter.ArrivalCityId)) continue;
                    var price = await gateway.CalculateFlightAsync(service.PricePackageId.Value, charter.Id, date, ages, ct);
                    if (price is not null) { match = (charter, price); break; }
                }
                if (match is null) { ok = false; break; }
                segments.Add(match.Value); expectedFrom = match.Value.Charter.ArrivalCityId;
            }
            if (!ok || expectedFrom != to || segments.Count == 0) continue;
            var currencyId = segments[0].Price.CurrencyId;
            if (segments.Any(x => x.Price.CurrencyId != currencyId)) continue;
            var details = new List<FlightSegmentDetails>();
            foreach (var item in segments)
            {
                var depCity = await gateway.GetCityAsync(item.Charter.DepartureCityId, ct);
                var arrCity = await gateway.GetCityAsync(item.Charter.ArrivalCityId, ct);
                if (depCity is null || arrCity is null) { ok = false; break; }
                var depCountry = depCity.CountryId.HasValue ? await gateway.GetCountryAsync(depCity.CountryId.Value, ct) : null;
                var arrCountry = arrCity.CountryId.HasValue ? await gateway.GetCountryAsync(arrCity.CountryId.Value, ct) : null;
                if (depCountry is null || arrCountry is null) { ok = false; break; }
                var depAirport = await gateway.GetAirportByCodeAsync(item.Charter.DepartureAirportCode, ct);
                var arrAirport = await gateway.GetAirportByCodeAsync(item.Charter.ArrivalAirportCode, ct);
                var airline = await gateway.GetAirlineByCodeAsync(item.Charter.AirlineCode, ct);
                details.Add(new FlightSegmentDetails
                {
                    CharterId = item.Charter.Id, FlightNumber = item.Charter.FlightNumber,
                    Airline = new CodeReference { Id = airline?.Id, Code = item.Charter.AirlineCode, Name = airline?.Name },
                    Departure = new RoutePoint { Country = ToReference(depCountry), City = ToCityReference(depCity), Airport = new CodeReference { Id = depAirport?.Id, Code = item.Charter.DepartureAirportCode, Name = depAirport?.Name } },
                    Arrival = new RoutePoint { Country = ToReference(arrCountry), City = ToCityReference(arrCity), Airport = new CodeReference { Id = arrAirport?.Id, Code = item.Charter.ArrivalAirportCode, Name = arrAirport?.Name } }
                });
            }
            if (!ok) continue;
            var currency = await gateway.GetCurrencyAsync(currencyId, ct);
            return new SearchService { TourServiceId = service.Id, Name = service.Name,
                ServiceType = Type(1), Price = Money(segments.Sum(x => x.Price.Amount), currencyId, currency),
                Flight = new FlightServiceDetails { Segments = details.ToArray() } };
        }
        return null;
    }

    private async Task<SearchService> CreateHotelServiceAsync(TourServiceSnapshot service, HotelSnapshot hotel,
        CalculatedPrice price, DateOnly startDate, int nights, CancellationToken ct)
    {
        var city = await gateway.GetCityAsync(hotel.CityId, ct) ?? new NamedSnapshot(hotel.CityId, $"#{hotel.CityId}", CountryId: hotel.CountryId);
        var country = await gateway.GetCountryAsync(hotel.CountryId, ct) ?? new NamedSnapshot(hotel.CountryId, $"#{hotel.CountryId}");
        var currency = await gateway.GetCurrencyAsync(price.CurrencyId, ct);
        return new SearchService
        {
            TourServiceId = service.Id, Name = service.Name, ServiceType = Type(3), Price = Money(price.Amount, price.CurrencyId, currency),
            Hotel = new HotelServiceDetails { Id = hotel.Id, Code = hotel.Code, Name = hotel.Name, Country = ToReference(country), City = ToCityReference(city),
                CheckIn = startDate, CheckOut = startDate.AddDays(nights), Nights = nights,
                RoomType = await Reference(price.RoomTypeId, gateway.GetRoomTypeAsync, ct),
                RoomCategory = await Reference(price.RoomCategoryId, gateway.GetRoomCategoryAsync, ct),
                Accommodation = await Reference(price.AccommodationTypeId, gateway.GetAccommodationTypeAsync, ct),
                Meal = await Reference(price.MealTypeId, gateway.GetMealTypeAsync, ct) }
        };
    }

    private static bool AvailableOn(TourSnapshot tour, DateOnly date) => tour.DateMode == 1
        ? (!tour.AvailableFrom.HasValue || date >= tour.AvailableFrom) && (!tour.AvailableTo.HasValue || date <= tour.AvailableTo)
        : tour.AvailableDates.Contains(date);
    private static ServiceTypeReference Type(int id) => id == 1
        ? new ServiceTypeReference { Id = 1, Code = "Flight", Name = "Авиаперелёт" }
        : new ServiceTypeReference { Id = 3, Code = "Hotel", Name = "Проживание" };
    private static NamedReference ToReference(NamedSnapshot value) => new() { Id = value.Id, Name = value.Name };
    private static CityReference ToCityReference(NamedSnapshot value) => new() { Id = value.Id, Name = value.Name, CountryId = value.CountryId ?? 0 };
    private static Money Money(decimal amount, int currencyId, NamedSnapshot? currency) => new() { Amount = amount, CurrencyId = currencyId, CurrencyCode = currency?.Code, CurrencyName = currency?.Name };
    private static async Task<NamedReference?> Reference(int? id, Func<int, CancellationToken, Task<NamedSnapshot?>> loader, CancellationToken ct)
        => id.HasValue && await loader(id.Value, ct) is { } value ? ToReference(value) : null;
}

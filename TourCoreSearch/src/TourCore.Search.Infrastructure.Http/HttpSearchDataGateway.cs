using System.Collections.Concurrent;
using System.Net.Http.Json;
using TourCore.Search.Application;

namespace TourCore.Search.Infrastructure.Http;

internal sealed class HttpSearchDataGateway(IHttpClientFactory clients) : ISearchDataGateway
{
    private readonly HttpClient _core = clients.CreateClient("TourCore");
    private readonly HttpClient _pricing = clients.CreateClient("Pricing");
    private readonly ConcurrentDictionary<string, Task<object?>> _cache = new();

    public async Task<SearchFiltersSnapshot> LoadFiltersAsync(int[] countryIds, CancellationToken ct)
    {
        var departures = await LoadAll<NamedDto>(_core, "/api/v1/geography/cities?Filter.IsDeparturePoint=true", ct);
        var countries = await LoadAll<NamedDto>(_core, "/api/v1/geography/countries", ct);
        var destinationCities = new List<NamedDto>();
        foreach (var countryId in countryIds.Distinct())
            destinationCities.AddRange(await LoadAll<NamedDto>(_core, $"/api/v1/geography/cities?Filter.CountryId={countryId}", ct));
        var types = await LoadAll<NamedDto>(_core, "/api/v1/tours/tour-types", ct);
        var tours = (await LoadAll<TourFilterDto>(_core, "/api/v1/tours", ct)).Where(x => x.Status == 3)
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name }).ToArray();
        static NamedSnapshot Convert(NamedDto x) => new(x.Id, x.Name, x.Code, x.CountryId, x.ParentId);
        return new SearchFiltersSnapshot(departures.Select(Convert).ToArray(), countries.Select(Convert).ToArray(),
            destinationCities.GroupBy(x => x.Id).Select(x => Convert(x.First())).ToArray(), types.Select(Convert).ToArray(), tours.Select(Convert).ToArray());
    }

    public async Task<IReadOnlyList<TourSnapshot>> LoadToursAsync(int[] tourIds, int[] tourTypeIds, CancellationToken ct)
    {
        var tours = new List<TourDto>();
        if (tourIds.Length > 0)
        {
            foreach (var id in tourIds)
                if (await TryGet<TourDto>(_core, $"/api/v1/tours/{id}", ct) is { } tour) tours.Add(tour);
        }
        else
        {
            for (var page = 1; ; page++)
            {
                var response = await Get<Paged<TourListDto>>(_core, $"/api/v1/tours?page={page}&pageSize=100", ct);
                foreach (var item in response.Items.Where(x => x.Status == 3))
                    if (await TryGet<TourDto>(_core, $"/api/v1/tours/{item.Id}", ct) is { } tour) tours.Add(tour);
                if (page * response.PageSize >= response.TotalCount) break;
            }
        }

        var result = new List<TourSnapshot>();
        foreach (var tour in tours.Where(x => x.Status == 3 && (tourTypeIds.Length == 0 || x.TourTypes.Any(t => tourTypeIds.Contains(t.Id)))))
        {
            var services = await Get<TourServiceDto[]>(_core, $"/api/v1/tours/{tour.Id}/services", ct);
            var snapshots = new List<TourServiceSnapshot>();
            foreach (var service in services.OrderBy(x => x.OrderIndex))
            {
                var flights = service.ServiceTypeId == 1
                    ? await Get<FlightGroupDto[]>(_core, $"/api/v1/tours/{tour.Id}/services/{service.Id}/flights", ct) : [];
                var hotels = service.ServiceTypeId == 3
                    ? await Get<HotelGroupDto[]>(_core, $"/api/v1/tours/{tour.Id}/services/{service.Id}/hotels", ct) : [];
                snapshots.Add(new TourServiceSnapshot(service.Id, service.ServiceTypeId, service.PricePackageId, service.Name,
                    service.OrderIndex, service.IsHidden, service.IsOptional,
                    flights.Select(x => new FlightGroupSnapshot(x.Id, x.Priority, x.OrderIndex,
                        x.Flights.Select(f => new FlightTemplateSnapshot(f.Id, f.OrderIndex, f.DepartureCityIds, f.ArrivalCityIds, f.FlightIds)).ToArray())).ToArray(),
                    hotels.Select(x => new HotelGroupSnapshot(x.Id, x.Priority, x.OrderIndex,
                        x.Hotels.Select(h => new HotelTemplateSnapshot(h.Id, h.OrderIndex, h.CountryId, h.CityIds, h.DurationsInNights, h.HotelIds)).ToArray())).ToArray()));
            }
            result.Add(new TourSnapshot(tour.Id, tour.Name, tour.Status, tour.CurrencyId, tour.DateMode,
                tour.AvailableDateFrom.HasValue ? DateOnly.FromDateTime(tour.AvailableDateFrom.Value) : null,
                tour.AvailableDateTo.HasValue ? DateOnly.FromDateTime(tour.AvailableDateTo.Value) : null,
                tour.AvailableDates.Select(DateOnly.FromDateTime).ToArray(),
                tour.TourTypes.Select(x => new NamedSnapshot(x.Id, x.Name)).ToArray(), snapshots.ToArray()));
        }
        return result;
    }

    public async Task<HotelSnapshot?> GetHotelAsync(int id, CancellationToken ct)
    {
        var item = await Cached<HotelDto>($"hotel:{id}", () => TryGet<HotelDto>(_core, $"/api/v1/hotels/{id}", ct));
        return item is null ? null : new HotelSnapshot(item.Id, item.CountryId, item.CityId, item.Code ?? "", item.Name);
    }

    public async Task<CharterSnapshot?> GetCharterAsync(int id, CancellationToken ct)
    {
        var item = await Cached<CharterDto>($"charter:{id}", () => TryGet<CharterDto>(_core, $"/api/v1/avia/charters/{id}", ct));
        return item is null ? null : new CharterSnapshot(item.Id, item.DepartureCityId, item.ArrivalCityId,
            item.DepartureAirportCode ?? "", item.ArrivalAirportCode ?? "", item.AirlineCode ?? "", item.FlightNumber);
    }

    public Task<NamedSnapshot?> GetCountryAsync(int id, CancellationToken ct) => NamedById("country", "/api/v1/geography/countries", id, ct);
    public Task<NamedSnapshot?> GetCityAsync(int id, CancellationToken ct) => NamedById("city", "/api/v1/geography/cities", id, ct);
    public Task<NamedSnapshot?> GetCurrencyAsync(int id, CancellationToken ct) => NamedById("currency", "/api/v1/finance/rates", id, ct);
    public Task<NamedSnapshot?> GetRoomTypeAsync(int id, CancellationToken ct) => NamedById("room-type", "/api/v1/hotels/room-types", id, ct);
    public Task<NamedSnapshot?> GetRoomCategoryAsync(int id, CancellationToken ct) => NamedById("room-category", "/api/v1/hotels/room-categories", id, ct);
    public Task<NamedSnapshot?> GetAccommodationTypeAsync(int id, CancellationToken ct) => NamedById("accommodation", "/api/v1/hotels/accommodation-types", id, ct);
    public Task<NamedSnapshot?> GetMealTypeAsync(int id, CancellationToken ct) => NamedById("meal", "/api/v1/hotels/meal-types", id, ct);

    public async Task<NamedSnapshot?> GetAirportByCodeAsync(string code, CancellationToken ct)
    {
        var items = await Cached<NamedDto[]>("airports", async () => (await Get<Paged<NamedDto>>(_core, "/api/v1/avia/airports?page=1&pageSize=100", ct)).Items);
        var item = items?.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
        return item is null ? null : new NamedSnapshot(item.Id, item.Name, item.Code, item.CountryId);
    }

    public async Task<NamedSnapshot?> GetAirlineByCodeAsync(string code, CancellationToken ct)
    {
        var items = await Cached<NamedDto[]>("airlines", async () => (await Get<Paged<NamedDto>>(_core, "/api/v1/avia/airlines?page=1&pageSize=100", ct)).Items);
        var item = items?.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
        return item is null ? null : new NamedSnapshot(item.Id, item.Name, item.Code);
    }

    public async Task<CalculatedPrice?> CalculateFlightAsync(int pricePackageId, int charterId, DateOnly date,
        IReadOnlyCollection<int> passengerAges, CancellationToken ct)
    {
        var blocks = await ActiveBlocks(pricePackageId, 1, ct);
        var prices = new List<(FlightPriceDto Price, PriceBlockDto Block)>();
        foreach (var block in blocks)
        foreach (var price in await Get<FlightPriceDto[]>(_pricing, $"/api/pricing/flight-prices?priceBlockId={block.Id}&charterId={charterId}", ct))
            if (price.TravelDateFrom <= date && price.TravelDateTo >= date && DayMatches(price.DaysOfWeekMask, date)
                && (!price.SaleDateFrom.HasValue || DateOnly.FromDateTime(DateTime.UtcNow) >= price.SaleDateFrom)
                && (!price.SaleDateTo.HasValue || DateOnly.FromDateTime(DateTime.UtcNow) <= price.SaleDateTo)) prices.Add((price, block));
        if (prices.Count == 0) return null;
        decimal total = 0; int? currencyId = null;
        foreach (var age in passengerAges)
        {
            var selected = prices.Where(x => (!x.Price.AgeFrom.HasValue || age >= x.Price.AgeFrom) && (!x.Price.AgeTo.HasValue || age <= x.Price.AgeTo))
                .OrderByDescending(x => x.Price.Priority).ThenByDescending(x => x.Price.Id).FirstOrDefault();
            if (selected.Price is null) return null;
            var selectedCurrency = selected.Price.CurrencyId ?? selected.Block.CurrencyId;
            if (currencyId.HasValue && currencyId != selectedCurrency) return null;
            currencyId = selectedCurrency; total += selected.Price.BruttoAmount ?? selected.Price.NettoAmount ?? 0;
        }
        return currencyId.HasValue ? new CalculatedPrice(total, currencyId.Value) : null;
    }

    public async Task<CalculatedPrice?> CalculateHotelAsync(int pricePackageId, int hotelId, DateOnly checkIn,
        int nights, IReadOnlyCollection<int> passengerAges, CancellationToken ct)
    {
        var lastNight = checkIn.AddDays(nights - 1);
        var candidates = new List<(HotelRuleDto Rule, PriceBlockDto Block)>();
        foreach (var block in await ActiveBlocks(pricePackageId, 3, ct))
        foreach (var rule in await Get<HotelRuleDto[]>(_pricing, $"/api/pricing/hotel-rules?priceBlockId={block.Id}&hotelId={hotelId}", ct))
            if (rule.Model == 1 && rule.StayDateFrom <= checkIn && rule.StayDateTo >= lastNight
                && (!rule.CheckInDateFrom.HasValue || checkIn >= rule.CheckInDateFrom)
                && (!rule.CheckInDateTo.HasValue || checkIn <= rule.CheckInDateTo)
                && (!rule.MinNights.HasValue || nights >= rule.MinNights) && (!rule.MaxNights.HasValue || nights <= rule.MaxNights)
                && Enumerable.Range(0, nights).All(day => DayMatches(rule.DaysOfWeekMask, checkIn.AddDays(day)))) candidates.Add((rule, block));
        var selected = candidates.OrderByDescending(x => x.Rule.Priority).ThenByDescending(x => x.Rule.Id).FirstOrDefault();
        if (selected.Rule is null) return null;
        var amount = selected.Rule.BruttoAmount ?? selected.Rule.NettoAmount;
        if (!amount.HasValue) return null;
        int? applicationCount = selected.Rule.ApplicationPeriod switch
        {
            1 => 1,
            2 => nights,
            3 => nights + 1,
            _ => null
        };
        if (!applicationCount.HasValue) return null;
        int? objectCount = selected.Rule.ApplicationObject switch
        {
            1 => 1,
            2 => passengerAges.Count,
            _ => null
        };
        if (!objectCount.HasValue) return null;
        amount *= applicationCount.Value * objectCount.Value;
        return new CalculatedPrice(amount.Value, selected.Rule.CurrencyId ?? selected.Block.CurrencyId, selected.Rule.Id,
            selected.Rule.RoomTypeId, selected.Rule.RoomCategoryId, selected.Rule.AccommodationTypeId, selected.Rule.MealTypeId);
    }

    private async Task<PriceBlockDto[]> ActiveBlocks(int packageId, int serviceTypeId, CancellationToken ct)
        => (await Cached<PriceBlockDto[]>($"blocks:{packageId}", async () => (PriceBlockDto[]?)await Get<PriceBlockDto[]>(_pricing, $"/api/pricing/blocks?pricePackageId={packageId}", ct)) ?? [])
            .Where(x => x.ServiceTypeId == serviceTypeId && x.State is 2 or 3).ToArray();
    private async Task<NamedSnapshot?> NamedById(string kind, string route, int id, CancellationToken ct)
    {
        var item = await Cached<NamedDto>($"{kind}:{id}", () => TryGet<NamedDto>(_core, $"{route}/{id}", ct));
        return item is null ? null : new NamedSnapshot(item.Id, item.Name, item.Code, item.CountryId);
    }
    private async Task<T?> Cached<T>(string key, Func<Task<T?>> factory) where T : class
        => (T?)await _cache.GetOrAdd(key, async _ => await factory());
    private static async Task<T> Get<T>(HttpClient client, string route, CancellationToken ct)
    {
        using var response = await client.GetAsync(route, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct) ?? throw new InvalidOperationException($"Empty response from {route}.");
    }
    private static async Task<T[]> LoadAll<T>(HttpClient client, string route, CancellationToken ct)
    {
        var separator = route.Contains('?') ? '&' : '?';
        var result = new List<T>();
        for (var page = 1; ; page++)
        {
            var response = await Get<Paged<T>>(client, $"{route}{separator}Page={page}&PageSize=100", ct);
            result.AddRange(response.Items);
            if (page * response.PageSize >= response.TotalCount) return result.ToArray();
        }
    }
    private static async Task<T?> TryGet<T>(HttpClient client, string route, CancellationToken ct) where T : class
    {
        using var response = await client.GetAsync(route, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
    }
    private static bool DayMatches(byte mask, DateOnly date)
    {
        var bit = date.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)date.DayOfWeek - 1;
        return (mask & (1 << bit)) != 0;
    }

    private sealed class Paged<T> { public T[] Items { get; init; } = []; public int PageSize { get; init; } public int TotalCount { get; init; } }
    private sealed class TourListDto { public int Id { get; init; } public int Status { get; init; } }
    private sealed class TourFilterDto { public int Id { get; init; } public string Name { get; init; } = null!; public int Status { get; init; } }
    private sealed class TourDto { public int Id { get; init; } public string Name { get; init; } = null!; public int Status { get; init; } public int CurrencyId { get; init; } public int DateMode { get; init; } public DateTime? AvailableDateFrom { get; init; } public DateTime? AvailableDateTo { get; init; } public DateTime[] AvailableDates { get; init; } = []; public NamedDto[] TourTypes { get; init; } = []; }
    private sealed class TourServiceDto { public int Id { get; init; } public int ServiceTypeId { get; init; } public int? PricePackageId { get; init; } public string Name { get; init; } = null!; public int OrderIndex { get; init; } public bool IsHidden { get; init; } public bool IsOptional { get; init; } }
    private sealed class FlightGroupDto { public int Id { get; init; } public int Priority { get; init; } public int OrderIndex { get; init; } public FlightDto[] Flights { get; init; } = []; }
    private sealed class FlightDto { public int Id { get; init; } public int OrderIndex { get; init; } public int[] DepartureCityIds { get; init; } = []; public int[] ArrivalCityIds { get; init; } = []; public int[] FlightIds { get; init; } = []; }
    private sealed class HotelGroupDto { public int Id { get; init; } public int Priority { get; init; } public int OrderIndex { get; init; } public HotelTemplateDto[] Hotels { get; init; } = []; }
    private sealed class HotelTemplateDto { public int Id { get; init; } public int OrderIndex { get; init; } public int CountryId { get; init; } public int[] CityIds { get; init; } = []; public int[] DurationsInNights { get; init; } = []; public int[] HotelIds { get; init; } = []; }
    private sealed class HotelDto { public int Id { get; init; } public int CountryId { get; init; } public int CityId { get; init; } public string? Code { get; init; } public string Name { get; init; } = null!; }
    private sealed class CharterDto { public int Id { get; init; } public int DepartureCityId { get; init; } public int ArrivalCityId { get; init; } public string? DepartureAirportCode { get; init; } public string? ArrivalAirportCode { get; init; } public string? AirlineCode { get; init; } public string FlightNumber { get; init; } = null!; }
    private sealed class NamedDto { public int Id { get; init; } public string Name { get; init; } = null!; public string? Code { get; init; } public int? CountryId { get; init; } public int? ParentId { get; init; } }
    private sealed class PriceBlockDto { public int Id { get; init; } public int ServiceTypeId { get; init; } public int CurrencyId { get; init; } public byte State { get; init; } }
    private sealed class FlightPriceDto { public int Id { get; init; } public int CharterId { get; init; } public DateOnly TravelDateFrom { get; init; } public DateOnly TravelDateTo { get; init; } public byte DaysOfWeekMask { get; init; } public DateOnly? SaleDateFrom { get; init; } public DateOnly? SaleDateTo { get; init; } public short? AgeFrom { get; init; } public short? AgeTo { get; init; } public decimal? NettoAmount { get; init; } public decimal? BruttoAmount { get; init; } public int? CurrencyId { get; init; } public int Priority { get; init; } }
    private sealed class HotelRuleDto { public int Id { get; init; } public int RoomTypeId { get; init; } public int RoomCategoryId { get; init; } public int? AccommodationTypeId { get; init; } public int? MealTypeId { get; init; } public byte Model { get; init; } public int Priority { get; init; } public DateOnly StayDateFrom { get; init; } public DateOnly StayDateTo { get; init; } public DateOnly? CheckInDateFrom { get; init; } public DateOnly? CheckInDateTo { get; init; } public byte DaysOfWeekMask { get; init; } public short? MinNights { get; init; } public short? MaxNights { get; init; } public byte ApplicationObject { get; init; } public byte ApplicationPeriod { get; init; } public decimal? NettoAmount { get; init; } public decimal? BruttoAmount { get; init; } public int? CurrencyId { get; init; } }
}

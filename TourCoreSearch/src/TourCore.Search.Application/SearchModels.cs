namespace TourCore.Search.Application;

public sealed record TourSnapshot(int Id, string Name, int Status, int CurrencyId, int DateMode,
    DateOnly? AvailableFrom, DateOnly? AvailableTo, DateOnly[] AvailableDates,
    NamedSnapshot[] Types, TourServiceSnapshot[] Services);

public sealed record TourServiceSnapshot(int Id, int ServiceTypeId, int? PricePackageId, string Name,
    int OrderIndex, bool IsHidden, bool IsOptional, FlightGroupSnapshot[] Flights, HotelGroupSnapshot[] Hotels);

public sealed record FlightGroupSnapshot(int Id, int Priority, int OrderIndex, FlightTemplateSnapshot[] Flights);
public sealed record FlightTemplateSnapshot(int Id, int OrderIndex, int[] DepartureCityIds,
    int[] ArrivalCityIds, int[] CharterIds);
public sealed record HotelGroupSnapshot(int Id, int Priority, int OrderIndex, HotelTemplateSnapshot[] Hotels);
public sealed record HotelTemplateSnapshot(int Id, int OrderIndex, int CountryId, int[] CityIds,
    int[] DurationsInNights, int[] HotelIds);

public sealed record CharterSnapshot(int Id, int DepartureCityId, int ArrivalCityId,
    string DepartureAirportCode, string ArrivalAirportCode, string AirlineCode, string FlightNumber);
public sealed record HotelSnapshot(int Id, int CountryId, int CityId, string Code, string Name);
public sealed record NamedSnapshot(int Id, string Name, string? Code = null, int? CountryId = null, int? ParentId = null);
public sealed record SearchFiltersSnapshot(NamedSnapshot[] DepartureCities, NamedSnapshot[] Countries,
    NamedSnapshot[] DestinationCities, NamedSnapshot[] TourTypes, NamedSnapshot[] Tours);
public sealed record CalculatedPrice(decimal Amount, int CurrencyId, int? RuleId = null,
    int? RoomTypeId = null, int? RoomCategoryId = null, int? AccommodationTypeId = null, int? MealTypeId = null);

public interface ISearchDataGateway
{
    Task<IReadOnlyList<TourSnapshot>> LoadToursAsync(int[] tourIds, int[] tourTypeIds, CancellationToken ct);
    Task<SearchFiltersSnapshot> LoadFiltersAsync(int[] countryIds, CancellationToken ct);
    Task<HotelSnapshot?> GetHotelAsync(int id, CancellationToken ct);
    Task<CharterSnapshot?> GetCharterAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetCountryAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetCityAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetAirportByCodeAsync(string code, CancellationToken ct);
    Task<NamedSnapshot?> GetAirlineByCodeAsync(string code, CancellationToken ct);
    Task<NamedSnapshot?> GetCurrencyAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetRoomTypeAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetRoomCategoryAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetAccommodationTypeAsync(int id, CancellationToken ct);
    Task<NamedSnapshot?> GetMealTypeAsync(int id, CancellationToken ct);
    Task<CalculatedPrice?> CalculateFlightAsync(int pricePackageId, int charterId, DateOnly date,
        IReadOnlyCollection<int> passengerAges, CancellationToken ct);
    Task<CalculatedPrice?> CalculateHotelAsync(int pricePackageId, int hotelId, DateOnly checkIn,
        int nights, IReadOnlyCollection<int> passengerAges, CancellationToken ct);
}

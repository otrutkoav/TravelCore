namespace TourCore.Pricing.Contracts.Availability;

/// <summary>Доступные для тура авиационные справочные значения, имеющие цены в пакете.</summary>
public sealed class FlightPriceAvailabilityDto
{
    public int PricePackageId { get; init; }
    public int[] CharterIds { get; init; } = [];
    public int[] AirClassIds { get; init; } = [];
}

/// <summary>Доступные для тура гостиничные справочные значения, имеющие цены в пакете.</summary>
public sealed class HotelPriceAvailabilityDto
{
    public int PricePackageId { get; init; }
    public int[] HotelIds { get; init; } = [];
    public int[] RoomTypeIds { get; init; } = [];
    public int[] RoomCategoryIds { get; init; } = [];
    public int[] AccommodationTypeIds { get; init; } = [];
    public int[] MealTypeIds { get; init; } = [];
}

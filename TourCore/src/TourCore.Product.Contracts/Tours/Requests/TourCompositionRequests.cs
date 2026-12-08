namespace TourCore.Contracts.Tours;

public sealed class CreateTourServiceRequest
{
    public long ExpectedTourRevision { get; set; }
    public int ServiceTypeId { get; set; }
    public int? PricePackageId { get; set; }
    public string Name { get; set; }
    public int? ParentServiceId { get; set; }
    public bool IsHidden { get; set; }
    public bool IsRemovable { get; set; }
    public bool IsOptional { get; set; }
}

public sealed class UpdateTourServiceRequest
{
    public long ExpectedTourRevision { get; set; }
    public int? PricePackageId { get; set; }
    public string Name { get; set; }
    public int? ParentServiceId { get; set; }
    public bool IsHidden { get; set; }
    public bool IsRemovable { get; set; }
    public bool IsOptional { get; set; }
}

public sealed class ReorderTourServicesRequest
{
    public long ExpectedTourRevision { get; set; }
    public ICollection<int> ServiceIds { get; set; } = new List<int>();
}

public sealed class ReplaceTourFlightsRequest
{
    public long ExpectedTourRevision { get; set; }
    public ICollection<TourFlightGroupRequest> Groups { get; set; } = new List<TourFlightGroupRequest>();
}

public sealed class TourFlightGroupRequest
{
    public string Name { get; set; }
    public int Priority { get; set; }
    public int OrderIndex { get; set; }
    public ICollection<TourFlightRequest> Flights { get; set; } = new List<TourFlightRequest>();
}

public sealed class TourFlightRequest
{
    public int OrderIndex { get; set; }
    public ICollection<int> DepartureCountryIds { get; set; } = new List<int>();
    public ICollection<int> DepartureCityIds { get; set; } = new List<int>();
    public ICollection<int> ArrivalCountryIds { get; set; } = new List<int>();
    public ICollection<int> ArrivalCityIds { get; set; } = new List<int>();
    public ICollection<int> AirlineIds { get; set; } = new List<int>();
    public ICollection<int> FlightIds { get; set; } = new List<int>();
    public ICollection<int> DepartureAirportIds { get; set; } = new List<int>();
    public ICollection<int> ArrivalAirportIds { get; set; } = new List<int>();
    public ICollection<int> FareIds { get; set; } = new List<int>();
    public int? MinConnectionMinutes { get; set; }
    public int? MaxConnectionMinutes { get; set; }
}

public sealed class ReplaceTourHotelsRequest
{
    public long ExpectedTourRevision { get; set; }
    public ICollection<TourHotelGroupRequest> Groups { get; set; } = new List<TourHotelGroupRequest>();
}

public sealed class TourHotelGroupRequest
{
    public string Name { get; set; }
    public int Priority { get; set; }
    public int OrderIndex { get; set; }
    public ICollection<TourHotelRequest> Hotels { get; set; } = new List<TourHotelRequest>();
}

public sealed class TourHotelRequest
{
    public int OrderIndex { get; set; }
    public int CountryId { get; set; }
    public ICollection<int> CityIds { get; set; } = new List<int>();
    public ICollection<int> DurationsInNights { get; set; } = new List<int>();
    public ICollection<int> HotelIds { get; set; } = new List<int>();
}

public abstract class TourTransferRequestBase
{
    public long ExpectedTourRevision { get; set; }
    public ICollection<int> DepartureCountryIds { get; set; } = new List<int>();
    public ICollection<int> DepartureCityIds { get; set; } = new List<int>();
    public ICollection<int> ArrivalCountryIds { get; set; } = new List<int>();
    public ICollection<int> ArrivalCityIds { get; set; } = new List<int>();
    public ICollection<int> TransportIds { get; set; } = new List<int>();
    public TimeSpan DepartureTimeFrom { get; set; }
    public TimeSpan DepartureTimeTo { get; set; } = new(23, 59, 59);
    public TimeSpan ArrivalTimeFrom { get; set; }
    public TimeSpan ArrivalTimeTo { get; set; } = new(23, 59, 59);
}

public sealed class ReplaceTourBusTransferRequest : TourTransferRequestBase
{
    public ICollection<int> BusTransferIds { get; set; } = new List<int>();
    public ICollection<int> BoardingPointIds { get; set; } = new List<int>();
}

public sealed class ReplaceTourRailwayTransferRequest : TourTransferRequestBase
{
    public ICollection<int> RailwayTransferIds { get; set; } = new List<int>();
}

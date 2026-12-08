using TourCore.Application.Tours;
using TourCore.Contracts.Tours;

namespace TourCore.Admin.Api.Controllers.Tours;

internal static class TourCompositionRequestMappings
{
    public static CreateTourServiceCommand ToCommand(
        this CreateTourServiceRequest request,
        int tourId) => new()
    {
        TourId = tourId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        ServiceTypeId = request.ServiceTypeId,
        PricePackageId = request.PricePackageId,
        Name = request.Name,
        ParentServiceId = request.ParentServiceId,
        IsHidden = request.IsHidden,
        IsRemovable = request.IsRemovable,
        IsOptional = request.IsOptional
    };

    public static UpdateTourServiceCommand ToCommand(
        this UpdateTourServiceRequest request,
        int tourId,
        int id) => new()
    {
        TourId = tourId,
        Id = id,
        ExpectedTourRevision = request.ExpectedTourRevision,
        PricePackageId = request.PricePackageId,
        Name = request.Name,
        ParentServiceId = request.ParentServiceId,
        IsHidden = request.IsHidden,
        IsRemovable = request.IsRemovable,
        IsOptional = request.IsOptional
    };

    public static ReorderTourServicesCommand ToCommand(
        this ReorderTourServicesRequest request,
        int tourId) => new()
    {
        TourId = tourId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        ServiceIds = request.ServiceIds ?? []
    };

    public static ReplaceTourFlightsCommand ToCommand(
        this ReplaceTourFlightsRequest request,
        int tourId,
        int serviceId) => new()
    {
        TourId = tourId,
        TourServiceId = serviceId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        Groups = (request.Groups ?? []).Select(group => new TourFlightGroupInput
        {
            Name = group.Name,
            Priority = group.Priority,
            OrderIndex = group.OrderIndex,
            Flights = (group.Flights ?? []).Select(flight => new TourFlightInput
            {
                OrderIndex = flight.OrderIndex,
                DepartureCountryIds = flight.DepartureCountryIds ?? [],
                DepartureCityIds = flight.DepartureCityIds ?? [],
                ArrivalCountryIds = flight.ArrivalCountryIds ?? [],
                ArrivalCityIds = flight.ArrivalCityIds ?? [],
                AirlineIds = flight.AirlineIds ?? [],
                FlightIds = flight.FlightIds ?? [],
                DepartureAirportIds = flight.DepartureAirportIds ?? [],
                ArrivalAirportIds = flight.ArrivalAirportIds ?? [],
                FareIds = flight.FareIds ?? [],
                MinConnectionMinutes = flight.MinConnectionMinutes,
                MaxConnectionMinutes = flight.MaxConnectionMinutes
            }).ToArray()
        }).ToArray()
    };

    public static ReplaceTourHotelsCommand ToCommand(
        this ReplaceTourHotelsRequest request,
        int tourId,
        int serviceId) => new()
    {
        TourId = tourId,
        TourServiceId = serviceId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        Groups = (request.Groups ?? []).Select(group => new TourHotelGroupInput
        {
            Name = group.Name,
            Priority = group.Priority,
            OrderIndex = group.OrderIndex,
            Hotels = (group.Hotels ?? []).Select(hotel => new TourHotelInput
            {
                OrderIndex = hotel.OrderIndex,
                CountryId = hotel.CountryId,
                CityIds = hotel.CityIds ?? [],
                DurationsInNights = hotel.DurationsInNights ?? [],
                HotelIds = hotel.HotelIds ?? []
            }).ToArray()
        }).ToArray()
    };

    public static ReplaceTourBusTransferCommand ToCommand(
        this ReplaceTourBusTransferRequest request,
        int tourId,
        int serviceId) => new()
    {
        TourId = tourId,
        TourServiceId = serviceId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        DepartureCountryIds = request.DepartureCountryIds ?? [],
        DepartureCityIds = request.DepartureCityIds ?? [],
        ArrivalCountryIds = request.ArrivalCountryIds ?? [],
        ArrivalCityIds = request.ArrivalCityIds ?? [],
        BusTransferIds = request.BusTransferIds ?? [],
        BoardingPointIds = request.BoardingPointIds ?? [],
        TransportIds = request.TransportIds ?? [],
        DepartureTimeFrom = request.DepartureTimeFrom,
        DepartureTimeTo = request.DepartureTimeTo,
        ArrivalTimeFrom = request.ArrivalTimeFrom,
        ArrivalTimeTo = request.ArrivalTimeTo
    };

    public static ReplaceTourRailwayTransferCommand ToCommand(
        this ReplaceTourRailwayTransferRequest request,
        int tourId,
        int serviceId) => new()
    {
        TourId = tourId,
        TourServiceId = serviceId,
        ExpectedTourRevision = request.ExpectedTourRevision,
        DepartureCountryIds = request.DepartureCountryIds ?? [],
        DepartureCityIds = request.DepartureCityIds ?? [],
        ArrivalCountryIds = request.ArrivalCountryIds ?? [],
        ArrivalCityIds = request.ArrivalCityIds ?? [],
        RailwayTransferIds = request.RailwayTransferIds ?? [],
        TransportIds = request.TransportIds ?? [],
        DepartureTimeFrom = request.DepartureTimeFrom,
        DepartureTimeTo = request.DepartureTimeTo,
        ArrivalTimeFrom = request.ArrivalTimeFrom,
        ArrivalTimeTo = request.ArrivalTimeTo
    };
}

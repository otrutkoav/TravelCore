using TourCore.Application.Avia.AirClasses.Commands;
using TourCore.Application.Avia.Aircrafts.Commands;
using TourCore.Application.Avia.Airlines.Commands;
using TourCore.Application.Avia.Airports.Commands;
using TourCore.Application.Avia.Charters.Commands;
using TourCore.Application.Avia.CharterSeasons.Commands;
using TourCore.Contracts.Avia.AirClasses;
using TourCore.Contracts.Avia.Aircrafts;
using TourCore.Contracts.Avia.Airlines;
using TourCore.Contracts.Avia.Airports;
using TourCore.Contracts.Avia.Charters;
using TourCore.Contracts.Avia.CharterSeasons;

namespace TourCore.Admin.Api.Controllers;

internal static class AviationRequestMappings
{
    public static CreateAirClassCommand ToCommand(this CreateAirClassRequest x) => new()
    {
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        Group = x.Group,
        SortOrder = x.SortOrder
    };

    public static UpdateAirClassCommand ToCommand(this UpdateAirClassRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        Group = x.Group,
        SortOrder = x.SortOrder
    };

    public static CreateAircraftCommand ToCommand(this CreateAircraftRequest x) => new()
    {
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn
    };

    public static UpdateAircraftCommand ToCommand(this UpdateAircraftRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn
    };

    public static CreateAirlineCommand ToCommand(this CreateAirlineRequest x) => new()
    {
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        IcaoCode = x.IcaoCode
    };

    public static UpdateAirlineCommand ToCommand(this UpdateAirlineRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        IcaoCode = x.IcaoCode
    };

    public static CreateAirportCommand ToCommand(this CreateAirportRequest x) => new()
    {
        CityId = x.CityId,
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        IcaoCode = x.IcaoCode,
        LetterCode = x.LetterCode
    };

    public static UpdateAirportCommand ToCommand(this UpdateAirportRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        CityId = x.CityId,
        Code = x.Code,
        Name = x.Name,
        NameEn = x.NameEn,
        IcaoCode = x.IcaoCode,
        LetterCode = x.LetterCode
    };

    public static CreateCharterCommand ToCommand(this CreateCharterRequest x) => new()
    {
        DepartureCityId = x.DepartureCityId,
        DepartureAirportCode = x.DepartureAirportCode,
        ArrivalCityId = x.ArrivalCityId,
        ArrivalAirportCode = x.ArrivalAirportCode,
        AirlineCode = x.AirlineCode,
        FlightNumber = x.FlightNumber,
        AircraftCode = x.AircraftCode,
        AirClassCode = x.AirClassCode,
        StopsCount = x.StopsCount,
        TimeChangesCode = x.TimeChangesCode
    };

    public static UpdateCharterCommand ToCommand(this UpdateCharterRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        DepartureCityId = x.DepartureCityId,
        DepartureAirportCode = x.DepartureAirportCode,
        ArrivalCityId = x.ArrivalCityId,
        ArrivalAirportCode = x.ArrivalAirportCode,
        AirlineCode = x.AirlineCode,
        FlightNumber = x.FlightNumber,
        AircraftCode = x.AircraftCode,
        AirClassCode = x.AirClassCode,
        StopsCount = x.StopsCount,
        TimeChangesCode = x.TimeChangesCode
    };

    public static CreateCharterSeasonCommand ToCommand(this CreateCharterSeasonRequest x) => new()
    {
        CharterId = x.CharterId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        DaysOfWeek = x.DaysOfWeek,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        IsNextDayArrival = x.IsNextDayArrival,
        Remark = x.Remark
    };

    public static UpdateCharterSeasonCommand ToCommand(this UpdateCharterSeasonRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        CharterId = x.CharterId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        DaysOfWeek = x.DaysOfWeek,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        IsNextDayArrival = x.IsNextDayArrival,
        Remark = x.Remark
    };
}

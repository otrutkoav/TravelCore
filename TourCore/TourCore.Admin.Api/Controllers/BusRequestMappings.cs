using TourCore.Application.Bus.BusSchedules.Commands;
using TourCore.Application.Bus.BusTransferPoints.Commands;
using TourCore.Application.Bus.BusTransfers.Commands;
using TourCore.Contracts.Bus.BusSchedules;
using TourCore.Contracts.Bus.BusTransferPoints;
using TourCore.Contracts.Bus.BusTransfers;

namespace TourCore.Admin.Api.Controllers;

internal static class BusRequestMappings
{
    public static CreateBusTransferCommand ToCommand(this CreateBusTransferRequest x) => new()
    {
        Name = x.Name,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId
    };

    public static UpdateBusTransferCommand ToCommand(this UpdateBusTransferRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Name = x.Name,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId
    };

    public static CreateBusTransferPointCommand ToCommand(this CreateBusTransferPointRequest x) => new()
    {
        BusTransferId = x.BusTransferId,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DayFrom = x.DayFrom,
        DayTo = x.DayTo
    };

    public static UpdateBusTransferPointCommand ToCommand(this UpdateBusTransferPointRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        BusTransferId = x.BusTransferId,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DayFrom = x.DayFrom,
        DayTo = x.DayTo
    };

    public static CreateBusScheduleCommand ToCommand(this CreateBusScheduleRequest x) => new()
    {
        BusTransferId = x.BusTransferId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DaysOfWeek = x.DaysOfWeek,
        DaysOnRoad = x.DaysOnRoad
    };

    public static UpdateBusScheduleCommand ToCommand(this UpdateBusScheduleRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        BusTransferId = x.BusTransferId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DaysOfWeek = x.DaysOfWeek,
        DaysOnRoad = x.DaysOnRoad
    };
}

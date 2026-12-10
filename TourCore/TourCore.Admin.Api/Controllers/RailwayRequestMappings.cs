using TourCore.Application.Railway.RailwayTransfers.Commands;
using TourCore.Application.Railway.TrainSchedules.Commands;
using TourCore.Contracts.Railway.RailwayTransfers;
using TourCore.Contracts.Railway.TrainSchedules;

namespace TourCore.Admin.Api.Controllers;

internal static class RailwayRequestMappings
{
    public static CreateRailwayTransferCommand ToCommand(this CreateRailwayTransferRequest x) => new()
    {
        Name = x.Name,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId
    };

    public static UpdateRailwayTransferCommand ToCommand(this UpdateRailwayTransferRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Name = x.Name,
        CountryFromId = x.CountryFromId,
        CityFromId = x.CityFromId,
        CountryToId = x.CountryToId,
        CityToId = x.CityToId
    };

    public static CreateTrainScheduleCommand ToCommand(this CreateTrainScheduleRequest x) => new()
    {
        RailwayTransferId = x.RailwayTransferId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DaysOfWeek = x.DaysOfWeek,
        DaysOnRoad = x.DaysOnRoad,
        Remark = x.Remark
    };

    public static UpdateTrainScheduleCommand ToCommand(this UpdateTrainScheduleRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        RailwayTransferId = x.RailwayTransferId,
        DateFrom = x.DateFrom,
        DateTo = x.DateTo,
        TimeFrom = x.TimeFrom,
        TimeTo = x.TimeTo,
        DaysOfWeek = x.DaysOfWeek,
        DaysOnRoad = x.DaysOnRoad,
        Remark = x.Remark
    };
}

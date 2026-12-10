using TourCore.Application.Seating.SeatingCells.Commands;
using TourCore.Application.Seating.VehiclePlans.Commands;
using TourCore.Application.Transportation.Transports.Commands;
using TourCore.Contracts.Seating.SeatingCells;
using TourCore.Contracts.Seating.VehiclePlans;
using TourCore.Contracts.Transportation.Transports;

namespace TourCore.Admin.Api.Controllers;

internal static class TransportRequestMappings
{
    public static CreateTransportCommand ToCommand(this CreateTransportRequest x) => new()
    {
        Name = x.Name, NameEn = x.NameEn, SeatsCount = x.SeatsCount, ShowOrder = x.ShowOrder
    };

    public static UpdateTransportCommand ToCommand(this UpdateTransportRequest x, int id) => new()
    {
        Id = id, ExpectedRevision = x.Revision, Name = x.Name,
        NameEn = x.NameEn, SeatsCount = x.SeatsCount, ShowOrder = x.ShowOrder
    };

    public static CreateVehiclePlanCommand ToCommand(this CreateVehiclePlanRequest x) => Map(x, new CreateVehiclePlanCommand());

    public static UpdateVehiclePlanCommand ToCommand(this UpdateVehiclePlanRequest x, int id)
    {
        var command = Map(x, new UpdateVehiclePlanCommand());
        command.Id = id;
        command.ExpectedRevision = x.Revision;
        return command;
    }

    public static CreateSeatingCellCommand ToCommand(this CreateSeatingCellRequest x) => Map(x, new CreateSeatingCellCommand());

    public static UpdateSeatingCellCommand ToCommand(this UpdateSeatingCellRequest x, int id)
    {
        var command = Map(x, new UpdateSeatingCellCommand());
        command.Id = id;
        command.ExpectedRevision = x.Revision;
        return command;
    }

    private static T Map<T>(CreateVehiclePlanRequest x, T command) where T : CreateVehiclePlanCommand
    {
        command.TransportId = x.TransportId;
        command.RowsCount = x.RowsCount;
        command.ColumnsCount = x.ColumnsCount;
        command.AreaNumber = x.AreaNumber;
        command.Name = x.Name;
        command.PlanOrientation = x.PlanOrientation;
        command.IsAircraft = x.IsAircraft;
        command.Dates = x.Dates;
        command.Comment = x.Comment;
        return command;
    }

    private static T Map<T>(CreateSeatingCellRequest x, T command) where T : CreateSeatingCellCommand
    {
        command.VehiclePlanId = x.VehiclePlanId;
        command.Number = x.Number;
        command.Type = x.Type;
        command.SeatsCount = x.SeatsCount;
        command.Index = x.Index;
        command.Border = x.Border;
        return command;
    }
}

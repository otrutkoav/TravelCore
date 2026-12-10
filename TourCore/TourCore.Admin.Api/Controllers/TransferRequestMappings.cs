using TourCore.Application.Transfers.TransferDirections.Commands;
using TourCore.Application.Transfers.Transfers.Commands;
using TourCore.Contracts.Transfers.TransferDirections;
using TourCore.Contracts.Transfers.Transfers;

namespace TourCore.Admin.Api.Controllers;

internal static class TransferRequestMappings
{
    public static CreateTransferDirectionCommand ToCommand(this CreateTransferDirectionRequest x) => new()
    {
        Name = x.Name
    };

    public static UpdateTransferDirectionCommand ToCommand(this UpdateTransferDirectionRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Name = x.Name
    };

    public static CreateTransferCommand ToCommand(this CreateTransferRequest x) => Map(x, new CreateTransferCommand());

    public static UpdateTransferCommand ToCommand(this UpdateTransferRequest x, int id)
    {
        var command = Map(x, new UpdateTransferCommand());
        command.Id = id;
        command.ExpectedRevision = x.Revision;
        return command;
    }

    private static TCommand Map<TCommand>(CreateTransferRequest x, TCommand command)
        where TCommand : CreateTransferCommand
    {
        command.Name = x.Name;
        command.NameEn = x.NameEn;
        command.TimeFrom = x.TimeFrom;
        command.TimeTo = x.TimeTo;
        command.DurationText = x.DurationText;
        command.PlaceFrom = x.PlaceFrom;
        command.PlaceTo = x.PlaceTo;
        command.IsMain = x.IsMain;
        command.CityId = x.CityId;
        command.DirectionId = x.DirectionId;
        command.Url = x.Url;
        command.ShowOrder = x.ShowOrder;
        command.AutoApplyFrom = x.AutoApplyFrom;
        command.AutoApplyTo = x.AutoApplyTo;
        return command;
    }
}

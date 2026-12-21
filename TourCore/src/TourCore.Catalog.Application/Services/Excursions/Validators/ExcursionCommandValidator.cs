using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Excursions.Commands;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Excursions.Validators;

public sealed class ExcursionCommandValidator
{
    public ExcursionDetails Validate(CreateExcursionCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return Validate(new ExcursionDetails(
            command.Name, command.NameEn, command.Code, command.CityId,
            command.MeetingPoint, command.EndPoint, command.Description,
            command.TimeFrom, command.TimeTo, command.EndDayOffset,
            command.AllowsWithoutTransport ?? command.TransportIds is not { Length: > 0 },
            command.TransportIds ?? [], command.StartHotelIds ?? [], command.IsDisabled ?? false));
    }

    public ExcursionDetails Validate(UpdateExcursionCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var errors = new Dictionary<string, string[]>();
        if (command.Id <= 0)
            errors["Id"] = [ErrorCode.GreaterThanZero];
        if (command.ExpectedRevision <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (!command.IsDisabled.HasValue)
            errors["IsDisabled"] = [ErrorCode.Required];
        if (!command.AllowsWithoutTransport.HasValue)
            errors["AllowsWithoutTransport"] = [ErrorCode.Required];
        return Validate(new ExcursionDetails(
            command.Name, command.NameEn, command.Code, command.CityId,
            command.MeetingPoint, command.EndPoint, command.Description,
            command.TimeFrom, command.TimeTo, command.EndDayOffset,
            command.AllowsWithoutTransport ?? false,
            command.TransportIds, command.StartHotelIds, command.IsDisabled ?? false), errors);
    }

    private static ExcursionDetails Validate(ExcursionDetails details, Dictionary<string, string[]> errors = null)
    {
        errors ??= new Dictionary<string, string[]>();
        if (details.CityId <= 0)
            errors["CityId"] = [ErrorCode.GreaterThanZero];
        if (string.IsNullOrWhiteSpace(details.Name))
            errors["Name"] = [ErrorCode.Required];
        else if (details.Name.Trim().Length > Excursion.NameLength)
            errors["Name"] = [ErrorCode.MaxLength];
        if (details.NameEn?.Trim().Length > Excursion.NameLength)
            errors["NameEn"] = [ErrorCode.MaxLength];
        if (details.Code?.Trim().Length > Excursion.CodeLength)
            errors["Code"] = [ErrorCode.MaxLength];
        if (details.MeetingPoint?.Trim().Length > Excursion.PlaceLength)
            errors["MeetingPoint"] = [ErrorCode.MaxLength];
        if (details.EndPoint?.Trim().Length > Excursion.PlaceLength)
            errors["EndPoint"] = [ErrorCode.MaxLength];
        if (details.Description?.Trim().Length > Excursion.DescriptionLength)
            errors["Description"] = [ErrorCode.MaxLength];
        if (!ServiceTimeInterval.IsValid(details.TimeFrom, details.TimeTo, details.EndDayOffset))
            errors["EndDayOffset"] = [ErrorCode.ServiceItemInvalidInterval];
        if (!ExcursionDetails.ValidIds(details.StartHotelIds))
            errors["StartHotelIds"] = [ErrorCode.ExcursionInvalidLinks];
        if (!ExcursionDetails.ValidIds(details.TransportIds))
            errors["TransportIds"] = [ErrorCode.ExcursionInvalidLinks];
        else if (!details.AllowsWithoutTransport && details.TransportIds.Length == 0)
            errors["TransportIds"] = [ErrorCode.ExcursionTransportRequired];
        if (errors.Count > 0)
            throw new ValidationException(errors);
        return details;
    }
}

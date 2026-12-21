using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceItems.Validators;

public sealed class ServiceItemCommandValidator
{
    public ServiceItemDetails Validate(CreateServiceItemCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return Validate(command.ServiceTypeId, new ServiceItemDetails(
            command.Name, command.NameEn, command.Code, command.CountryId, command.CityId,
            command.TimeFrom, command.TimeTo, command.EndDayOffset, command.IsDisabled ?? false));
    }

    public ServiceItemDetails Validate(UpdateServiceItemCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return Validate(command.ServiceTypeId, new ServiceItemDetails(
            command.Name, command.NameEn, command.Code, command.CountryId, command.CityId,
            command.TimeFrom, command.TimeTo, command.EndDayOffset, command.IsDisabled),
            command.Id, command.ExpectedRevision);
    }

    private static ServiceItemDetails Validate(int typeId, ServiceItemDetails details, int? id = null, long? revision = null)
    {
        var errors = new Dictionary<string, string[]>();
        if (id is <= 0)
            errors["Id"] = [ErrorCode.GreaterThanZero];
        if (revision is <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (typeId <= 0)
            errors["ServiceTypeId"] = [ErrorCode.GreaterThanZero];
        if (!details.IsValidForClass(typeId))
            errors["CountryId"] = [ErrorCode.VisaCountryRequired];
        if (details.CityId is <= 0)
            errors["CityId"] = [ErrorCode.GreaterThanZero];
        if (details.CountryId is <= 0)
            errors["CountryId"] = [ErrorCode.GreaterThanZero];
        if (string.IsNullOrWhiteSpace(details.Name))
            errors["Name"] = [ErrorCode.Required];
        else if (details.Name.Trim().Length > ServiceItem.NameLength)
            errors["Name"] = [ErrorCode.MaxLength];
        if (details.NameEn?.Trim().Length > ServiceItem.NameLength)
            errors["NameEn"] = [ErrorCode.MaxLength];
        if (details.Code?.Trim().Length > ServiceItem.CodeLength)
            errors["Code"] = [ErrorCode.MaxLength];
        if (!details.HasValidInterval())
            errors["EndDayOffset"] = [ErrorCode.ServiceItemInvalidInterval];
        if (!details.IsDisabled.HasValue)
            errors["IsDisabled"] = [ErrorCode.Required];
        if (errors.Count > 0)
            throw new ValidationException(errors);
        return details;
    }
}

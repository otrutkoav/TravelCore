using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Visas.Commands;

namespace TourCore.Application.Services.Visas.Validators;

public sealed class VisaCommandValidator
{
    public void Validate(SaveVisaDocumentCommand command)
    {
        var request = command.Request;
        var errors = ValidateRevision(command.Id, request.Revision, request.IsDisabled);
        if (string.IsNullOrWhiteSpace(request.Name))
            errors["Name"] = [ErrorCode.Required];
        else if (request.Name.Trim().Length > 200)
            errors["Name"] = [ErrorCode.MaxLength];
        if (request.Description?.Trim().Length > 2000)
            errors["Description"] = [ErrorCode.MaxLength];
        if (request.CountryIds == null || request.CountryIds.Any(id => id <= 0)
            || request.CountryIds.Distinct().Count() != request.CountryIds.Length)
            errors["CountryIds"] = [ErrorCode.VisaInvalidCountries];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }

    public void Validate(SaveVisaDeadlineCommand command)
    {
        var request = command.Request;
        var errors = ValidateRevision(command.Id, request.Revision, request.IsDisabled);
        if (request.ServiceItemId <= 0)
            errors["ServiceItemId"] = [ErrorCode.VisaInvalidService];
        if (request.CityId <= 0)
            errors["CityId"] = [ErrorCode.Required];
        if (request.ArrivalDate == default)
            errors["ArrivalDate"] = [ErrorCode.Required];
        if (request.SubmissionDate == default)
            errors["SubmissionDate"] = [ErrorCode.Required];
        else if (request.ArrivalDate != default && request.SubmissionDate > request.ArrivalDate)
            errors["SubmissionDate"] = [ErrorCode.VisaInvalidSubmission];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }

    private static Dictionary<string, string[]> ValidateRevision(int? id, long? revision, bool? disabled)
    {
        var errors = new Dictionary<string, string[]>();
        if (id is <= 0)
            errors["Id"] = [ErrorCode.GreaterThanZero];
        if (id.HasValue && revision is null or <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (id.HasValue && !disabled.HasValue)
            errors["IsDisabled"] = [ErrorCode.Required];
        return errors;
    }
}

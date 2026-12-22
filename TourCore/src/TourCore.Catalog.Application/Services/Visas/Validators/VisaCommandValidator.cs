using TourCore.Application.Common.Validation;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.Visas.Commands;

namespace TourCore.Application.Services.Visas.Validators;

public sealed class VisaCommandValidator
{
    public void Validate(VisaDocumentFields fields, int? id, long? expectedRevision)
    {
        var errors = CatalogWriteValidation.ValidateRevision(id, expectedRevision, fields.IsDisabled);
        if (string.IsNullOrWhiteSpace(fields.Name))
            errors["Name"] = [ErrorCode.Required];
        else if (fields.Name.Trim().Length > 200)
            errors["Name"] = [ErrorCode.MaxLength];
        if (fields.Description?.Trim().Length > 2000)
            errors["Description"] = [ErrorCode.MaxLength];
        if (fields.CountryIds == null || fields.CountryIds.Any(id => id <= 0)
            || fields.CountryIds.Distinct().Count() != fields.CountryIds.Length)
            errors["CountryIds"] = [ErrorCode.VisaInvalidCountries];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }

    public void Validate(VisaDeadlineFields fields, int? id, long? expectedRevision)
    {
        var errors = CatalogWriteValidation.ValidateRevision(id, expectedRevision, fields.IsDisabled);
        if (fields.ServiceItemId <= 0)
            errors["ServiceItemId"] = [ErrorCode.VisaInvalidService];
        if (fields.CityId <= 0)
            errors["CityId"] = [ErrorCode.Required];
        if (fields.ArrivalDate == default)
            errors["ArrivalDate"] = [ErrorCode.Required];
        if (fields.SubmissionDate == default)
            errors["SubmissionDate"] = [ErrorCode.Required];
        else if (fields.ArrivalDate != default && fields.SubmissionDate > fields.ArrivalDate)
            errors["SubmissionDate"] = [ErrorCode.VisaInvalidSubmission];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }
}

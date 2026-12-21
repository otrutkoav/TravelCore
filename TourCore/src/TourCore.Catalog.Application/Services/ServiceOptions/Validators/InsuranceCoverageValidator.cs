using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceOptions.Validators;

public sealed class InsuranceCoverageValidator
{
    public CoverageDetails Validate(SaveInsuranceCoverageRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (request.Revision <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (request.Coverage == null)
        {
            errors["Coverage"] = [ErrorCode.Required];
            throw new ValidationException(errors);
        }

        var profile = request.Coverage;
        var details = new CoverageDetails(profile.Program, profile.Territory, profile.Risks,
            profile.InsuredAmount, profile.Deductible, profile.RateId);
        if (string.IsNullOrWhiteSpace(details.Program))
            errors["Coverage.Program"] = [ErrorCode.Required];
        else if (details.Program.Trim().Length > 200)
            errors["Coverage.Program"] = [ErrorCode.MaxLength];
        if (string.IsNullOrWhiteSpace(details.Territory))
            errors["Coverage.Territory"] = [ErrorCode.Required];
        else if (details.Territory.Trim().Length > 500)
            errors["Coverage.Territory"] = [ErrorCode.MaxLength];
        if (!details.HasValidRisks())
            errors["Coverage.Risks"] = [ErrorCode.InsuranceInvalidRisks];
        if (!details.HasValidAmounts())
            errors["Coverage.InsuredAmount"] = [ErrorCode.InsuranceInvalidAmounts];
        if (errors.Count != 0)
            throw new ValidationException(errors);
        return details;
    }
}

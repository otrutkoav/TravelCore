using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceTypes.Commands;

namespace TourCore.Application.Services.ServiceTypes.Validators;

public sealed class UpdateServiceTypeCommandValidator
{
    public void ValidateAndThrow(UpdateServiceTypeCommand command)
    {
        var errors = Validate(command);
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    public IReadOnlyDictionary<string, string[]> Validate(UpdateServiceTypeCommand command)
    {
        var errors = new Dictionary<string, List<string>>();

        if (command is null)
        {
            CreateServiceTypeCommandValidator.AddError(errors, "General", ErrorCode.Required);
            return CreateServiceTypeCommandValidator.ToResult(errors);
        }

        if (command.Id <= 0)
            CreateServiceTypeCommandValidator.AddError(errors, "Id", ErrorCode.GreaterThanZero);

        if (command.ExpectedRevision <= 0)
        {
            CreateServiceTypeCommandValidator.AddError(
                errors,
                "Revision",
                ErrorCode.GreaterThanZero);
        }

        CreateServiceTypeCommandValidator.ValidateMode(command.IsRoute, command.RoutePointMode, false, errors);
        CreateServiceTypeCommandValidator.ValidateFields(
            command.Name,
            command.NameEn,
            command.Code,
            errors);
        return CreateServiceTypeCommandValidator.ToResult(errors);
    }
}

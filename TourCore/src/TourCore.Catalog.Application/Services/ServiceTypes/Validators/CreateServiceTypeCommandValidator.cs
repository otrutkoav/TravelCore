using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceTypes.Commands;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Application.Services.ServiceTypes.Validators;

public sealed class CreateServiceTypeCommandValidator
{
    public void ValidateAndThrow(CreateServiceTypeCommand command)
    {
        var errors = Validate(command);
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    public IReadOnlyDictionary<string, string[]> Validate(CreateServiceTypeCommand command)
    {
        var errors = new Dictionary<string, List<string>>();

        if (command is null)
        {
            AddError(errors, "General", ErrorCode.Required);
            return ToResult(errors);
        }

        ValidateMode(command.IsRoute, command.RoutePointMode, true, errors);
        ValidateFields(command.Name, command.NameEn, command.Code, errors);
        return ToResult(errors);
    }

    internal static void ValidateMode(
        bool? isRoute,
        RoutePointMode? mode,
        bool creating,
        IDictionary<string, List<string>> errors)
    {
        if (!mode.HasValue)
            return;

        if (!Enum.IsDefined(mode.Value)
            || (creating && mode.Value is not (RoutePointMode.None or RoutePointMode.Explicit))
            || (isRoute.HasValue && isRoute.Value != (mode.Value != RoutePointMode.None)))
            AddError(errors, "RoutePointMode", ErrorCode.ServiceTypeInvalidRouteMode);
    }

    internal static void ValidateFields(
        string name,
        string nameEn,
        string code,
        IDictionary<string, List<string>> errors)
    {
        if (string.IsNullOrWhiteSpace(name))
            AddError(errors, "Name", ErrorCode.Required);
        else if (name.Trim().Length > 50)
            AddError(errors, "Name", ErrorCode.MaxLength);

        if (!string.IsNullOrWhiteSpace(nameEn) && nameEn.Trim().Length > 50)
            AddError(errors, "NameEn", ErrorCode.MaxLength);

        if (!string.IsNullOrWhiteSpace(code) && code.Trim().Length > 10)
            AddError(errors, "Code", ErrorCode.MaxLength);
    }

    internal static void AddError(
        IDictionary<string, List<string>> errors,
        string field,
        string code)
    {
        if (!errors.TryGetValue(field, out var fieldErrors))
        {
            fieldErrors = [];
            errors[field] = fieldErrors;
        }

        fieldErrors.Add(code);
    }

    internal static IReadOnlyDictionary<string, string[]> ToResult(
        IDictionary<string, List<string>> errors) =>
        errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
}

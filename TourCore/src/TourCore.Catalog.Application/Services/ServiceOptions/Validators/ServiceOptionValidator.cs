using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceOptions.Validators;

internal static class ServiceOptionValidator
{
    public static ParameterDefinition[] Validate(SaveParametersCommand command)
    {
        if (command.ExpectedRevision <= 0)
            throw Invalid("Revision", ErrorCode.GreaterThanZero);
        if (command.Parameters == null || command.Parameters.Any(p => p?.Values == null || p.Values.Any(v => v == null)))
            throw Invalid("Parameters", ErrorCode.ServiceParametersInvalid);

        return command.Parameters.Select(p => new ParameterDefinition(
            p.Id, p.Code, p.Name, p.NameEn, p.SortOrder, p.IsDisabled, p.IsRequired,
            p.Values.Select(v => new ParameterValueDefinition(
                v.Id, v.Code, v.Name, v.NameEn, v.SortOrder, v.IsDisabled)).ToArray())).ToArray();
    }

    public static VariantChoice[] Validate(ResolveVariantCommand command)
    {
        ValidateOwner(command.ServiceTypeId, command.ExpectedRevision);
        if (command.Values == null || command.Values.Any(x => x == null))
            throw Invalid("Values", ErrorCode.ServiceVariantInvalid);
        return command.Values.Select(v => new VariantChoice(v.ParameterId, v.ValueId)).ToArray();
    }

    public static void Validate(SetVariantStateCommand command)
    {
        ValidateOwner(command.ServiceTypeId, command.ExpectedRevision);
        if (!command.IsDisabled.HasValue)
            throw Invalid("IsDisabled", ErrorCode.Required);
    }

    private static void ValidateOwner(int typeId, long revision)
    {
        var errors = new Dictionary<string, string[]>();
        if (typeId <= 0)
            errors["ServiceTypeId"] = [ErrorCode.GreaterThanZero];
        if (revision <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static ValidationException Invalid(string field, string code)
    {
        return new ValidationException(new Dictionary<string, string[]> { [field] = [code] });
    }
}

using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Partners.Commands;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Validators;

public sealed class PartnerCommandValidator
{
    public PartnerDetails Validate(CreatePartnerCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return ValidateDetails(command.Name, command.NameEn, command.FullName, command.Code,
            command.CityId, command.GroupId, command.IsDisabled ?? false, command.RoleCodes ?? []);
    }

    public PartnerDetails Validate(UpdatePartnerCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return ValidateDetails(command.Name, command.NameEn, command.FullName, command.Code,
            command.CityId, command.GroupId, command.IsDisabled, command.RoleCodes,
            command.Id, command.ExpectedRevision);
    }

    public void ValidateGroup(string name, string nameEn, bool? isDisabled, int? id = null, long? revision = null)
    {
        var errors = ValidateCommon(name, nameEn, isDisabled, id, revision);
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static PartnerDetails ValidateDetails(
        string name,
        string nameEn,
        string fullName,
        string code,
        int? cityId,
        int? groupId,
        bool? isDisabled,
        string[] roles,
        int? id = null,
        long? revision = null)
    {
        var errors = ValidateCommon(name, nameEn, isDisabled, id, revision);
        if (fullName?.Trim().Length > PartnerDetails.FullNameLength)
            errors["FullName"] = [ErrorCode.MaxLength];
        if (code?.Trim().Length > PartnerDetails.CodeLength)
            errors["Code"] = [ErrorCode.MaxLength];
        if (cityId is <= 0)
            errors["CityId"] = [ErrorCode.GreaterThanZero];
        if (groupId is <= 0)
            errors["GroupId"] = [ErrorCode.GreaterThanZero];
        if (roles == null)
            errors["RoleCodes"] = [ErrorCode.Required];
        else if (roles.Any(role => !PartnerRole.IsSupported(role)) || roles.Distinct().Count() != roles.Length)
            errors["RoleCodes"] = [ErrorCode.PartnerRolesInvalid];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return new PartnerDetails(name, nameEn, fullName, code, cityId, groupId, isDisabled.Value, roles);
    }

    private static Dictionary<string, string[]> ValidateCommon(
        string name,
        string nameEn,
        bool? isDisabled,
        int? id,
        long? revision)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(name))
            errors["Name"] = [ErrorCode.Required];
        else if (name.Trim().Length > PartnerDetails.NameLength)
            errors["Name"] = [ErrorCode.MaxLength];
        if (nameEn?.Trim().Length > PartnerDetails.NameLength)
            errors["NameEn"] = [ErrorCode.MaxLength];
        if (id is <= 0)
            errors["Id"] = [ErrorCode.GreaterThanZero];
        if (revision is <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (!isDisabled.HasValue)
            errors["IsDisabled"] = [ErrorCode.Required];
        return errors;
    }
}

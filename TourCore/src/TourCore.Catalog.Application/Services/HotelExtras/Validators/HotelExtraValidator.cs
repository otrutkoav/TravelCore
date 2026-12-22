using TourCore.Application.Common.Validation;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Validators;

public sealed class HotelExtraValidator
{
    public void Validate(HotelExtraTypeFields fields, int? id, long? expectedRevision)
    {
        var errors = CatalogWriteValidation.ValidateRevision(id, expectedRevision, fields.IsDisabled);
        if (string.IsNullOrWhiteSpace(fields.Name))
            errors["Name"] = [ErrorCode.Required];
        else if (fields.Name.Trim().Length > HotelExtraType.NameLength)
            errors["Name"] = [ErrorCode.MaxLength];
        if (fields.NameEn?.Trim().Length > HotelExtraType.NameLength)
            errors["NameEn"] = [ErrorCode.MaxLength];
        if (fields.Code?.Trim().Length > HotelExtraType.CodeLength)
            errors["Code"] = [ErrorCode.MaxLength];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }

    public void Validate(HotelExtraOfferFields fields, int? id, long? expectedRevision)
    {
        var errors = CatalogWriteValidation.ValidateRevision(id, expectedRevision, fields.IsDisabled);
        if (fields.HotelId <= 0)
            errors["HotelId"] = [ErrorCode.Required];
        if (fields.ExtraTypeId <= 0)
            errors["ExtraTypeId"] = [ErrorCode.Required];
        if (fields.Description?.Trim().Length > HotelExtraOffer.DescriptionLength)
            errors["Description"] = [ErrorCode.MaxLength];
        if (errors.Count != 0)
            throw new ValidationException(errors);
    }
}

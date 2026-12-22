#nullable enable
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;

namespace TourCore.Infrastructure.Postgres.Persistence;

internal static class ConstraintErrors
{
    // Cover races between reference/name validation and the actual write.
    public static Exception? Resolve(DbUpdateException exception)
    {
        if (exception.InnerException is not PostgresException postgres)
            return null;

        return (postgres.SqlState, postgres.ConstraintName) switch
        {
            (PostgresErrorCodes.UniqueViolation, "IX_HotelExtraTypes_Code") =>
                new ConflictException(ErrorMessages.HotelExtraTypeCodeExists, ErrorCode.HotelExtraTypeCodeExists),
            (PostgresErrorCodes.UniqueViolation, "IX_HotelExtraOffers_HotelId_ExtraTypeId") =>
                new ConflictException(ErrorMessages.HotelExtraOfferExists, ErrorCode.HotelExtraOfferExists),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_HotelExtraOffers_Hotels_HotelId") =>
                new ConflictException(ErrorMessages.HotelNotFound, ErrorCode.HotelNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_HotelExtraOffers_HotelExtraTypes_ExtraTypeId") =>
                new ConflictException(ErrorMessages.HotelExtraTypeNotFound, ErrorCode.HotelExtraTypeNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_InsuranceCoverageProfiles_Rates_RateId") =>
                new ConflictException(ErrorMessages.RateNotFound, ErrorCode.RateNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_InsuranceCoverageProfiles_ServiceVariants_VariantId") =>
                new ConflictException(ErrorMessages.ServiceVariantNotFound, ErrorCode.ServiceVariantNotFound),
            (PostgresErrorCodes.UniqueViolation, "UX_VisaDeadlines_Entry") =>
                new ConflictException(ErrorMessages.VisaDeadlineExists, ErrorCode.VisaDeadlineExists),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_VisaDocumentCountries_Countries_CountryId") =>
                new ConflictException(ErrorMessages.VisaInvalidCountries, ErrorCode.VisaInvalidCountries),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_VisaDeadlines_Cities_CityId") =>
                new ConflictException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_VisaDeadlines_ServiceItems_ServiceItemId") =>
                new ConflictException(ErrorMessages.ServiceItemNotFound, ErrorCode.ServiceItemNotFound),
            (PostgresErrorCodes.UniqueViolation, "IX_ServiceParameters_ServiceTypeId_Code" or "IX_ServiceParameterValues_ParameterId_Code") =>
                new ConflictException(ErrorMessages.ServiceParametersInvalid, ErrorCode.ServiceParametersInvalid),
            (PostgresErrorCodes.RestrictViolation or PostgresErrorCodes.ForeignKeyViolation, "FK_ServiceParameters_ServiceTypes_ServiceTypeId") =>
                new ConflictException(ErrorMessages.ServiceTypeInUse, ErrorCode.ServiceTypeInUse),
            (PostgresErrorCodes.UniqueViolation, "IX_ServiceItems_ServiceTypeId_Code") =>
                new ConflictException(ErrorMessages.ServiceItemCodeExists, ErrorCode.ServiceItemCodeExists),
            (PostgresErrorCodes.RestrictViolation or PostgresErrorCodes.ForeignKeyViolation, "FK_ServiceItems_ServiceTypes_ServiceTypeId")
                when exception.Entries.Any(entry => entry.State == EntityState.Deleted) =>
                new ConflictException(ErrorMessages.ServiceTypeInUse, ErrorCode.ServiceTypeInUse),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_ServiceItems_ServiceTypes_ServiceTypeId") =>
                new NotFoundException(ErrorMessages.ServiceTypeNotFound, ErrorCode.ServiceTypeNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_ServiceItems_Cities_CityId") =>
                new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_ServiceItems_Countries_CountryId") =>
                new NotFoundException(ErrorMessages.CountryNotFound, ErrorCode.CountryNotFound),
            (PostgresErrorCodes.UniqueViolation, "IX_Excursions_Code") =>
                new ConflictException(ErrorMessages.ExcursionCodeExists, ErrorCode.ExcursionCodeExists),
            (PostgresErrorCodes.UniqueViolation, "PK_ExcursionTransports" or "PK_ExcursionStartHotels") =>
                new ConflictException(ErrorMessages.ExcursionRevisionConflict, ErrorCode.ExcursionRevisionConflict),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_Excursions_Cities_CityId") =>
                new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_ExcursionStartHotels_Hotels_HotelId") =>
                new NotFoundException(ErrorMessages.HotelNotFound, ErrorCode.HotelNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_ExcursionTransports_Transports_TransportId") =>
                new NotFoundException(ErrorMessages.TransportNotFound, ErrorCode.TransportNotFound),
            (PostgresErrorCodes.UniqueViolation, "IX_Partners_Code") =>
                new ConflictException(ErrorMessages.PartnerCodeExists, ErrorCode.PartnerCodeExists),
            (PostgresErrorCodes.UniqueViolation, "PK_PartnerRoles") =>
                new ConflictException(ErrorMessages.PartnerRevisionConflict, ErrorCode.PartnerRevisionConflict),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_Partners_Cities_CityId") =>
                new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_Partners_PartnerGroups_GroupId") =>
                new NotFoundException(ErrorMessages.PartnerGroupNotFound, ErrorCode.PartnerGroupNotFound),
            (PostgresErrorCodes.UniqueViolation, "IX_GeoPointClasses_Name") =>
                new ConflictException(ErrorMessages.GeoPointClassNameExists, ErrorCode.GeoPointClassNameExists),
            (PostgresErrorCodes.UniqueViolation, "IX_GeoPoints_ClassId_CityId_Name") =>
                new ConflictException(ErrorMessages.GeoPointNameExists, ErrorCode.GeoPointNameExists),
            (PostgresErrorCodes.RestrictViolation, "FK_GeoPoints_GeoPointClasses_ClassId") =>
                new ConflictException(ErrorMessages.GeoPointClassInUse, ErrorCode.GeoPointClassInUse),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_GeoPoints_GeoPointClasses_ClassId")
                when exception.Entries.Any(entry => entry.State == EntityState.Deleted) =>
                new ConflictException(ErrorMessages.GeoPointClassInUse, ErrorCode.GeoPointClassInUse),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_GeoPoints_GeoPointClasses_ClassId") =>
                new NotFoundException(ErrorMessages.GeoPointClassNotFound, ErrorCode.GeoPointClassNotFound),
            (PostgresErrorCodes.ForeignKeyViolation, "FK_GeoPoints_Cities_CityId") =>
                new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound),
            (PostgresErrorCodes.UniqueViolation, "IX_ServiceTypes_Code") =>
                new ConflictException(ErrorMessages.ServiceTypeCodeExists, ErrorCode.ServiceTypeCodeExists),
            (PostgresErrorCodes.RestrictViolation or PostgresErrorCodes.ForeignKeyViolation, "FK_TourServices_ServiceTypes_ServiceTypeId")
                when exception.Entries.Any(entry => entry.State == EntityState.Deleted) =>
                new ConflictException(ErrorMessages.ServiceTypeInUse, ErrorCode.ServiceTypeInUse),
            _ => null
        };
    }
}

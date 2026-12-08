using TourCore.Application.Geography.Cities.Commands;
using TourCore.Application.Geography.Countries.Commands;
using TourCore.Application.Geography.Regions.Commands;
using TourCore.Application.Geography.Resorts.Commands;
using TourCore.Contracts.Geography.Cities;
using TourCore.Contracts.Geography.Countries;
using TourCore.Contracts.Geography.Regions;
using TourCore.Contracts.Geography.Resorts;

namespace TourCore.Admin.Api.Controllers;

internal static class GeographyRequestMappings
{
    public static CreateCountryCommand ToCommand(this CreateCountryRequest request) => new()
    {
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        IsoCode2 = request.IsoCode2,
        IsoCode3 = request.IsoCode3,
        SortOrder = request.SortOrder,
        DigitalCode = request.DigitalCode,
        CitizenshipName = request.CitizenshipName,
        CitizenshipNameEn = request.CitizenshipNameEn
    };

    public static UpdateCountryCommand ToCommand(this UpdateCountryRequest request, int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        IsoCode2 = request.IsoCode2,
        IsoCode3 = request.IsoCode3,
        SortOrder = request.SortOrder,
        DigitalCode = request.DigitalCode,
        CitizenshipName = request.CitizenshipName,
        CitizenshipNameEn = request.CitizenshipNameEn
    };

    public static CreateRegionCommand ToCommand(this CreateRegionRequest request) => new()
    {
        CountryId = request.CountryId,
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        SortOrder = request.SortOrder
    };

    public static UpdateRegionCommand ToCommand(this UpdateRegionRequest request, int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        CountryId = request.CountryId,
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        SortOrder = request.SortOrder
    };

    public static CreateCityCommand ToCommand(this CreateCityRequest request) => new()
    {
        CountryId = request.CountryId,
        RegionId = request.RegionId,
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        SortOrder = request.SortOrder,
        IsDeparturePoint = request.IsDeparturePoint,
        TimeZone = request.TimeZone,
        IataCode = request.IataCode,
        Coordinates = request.Coordinates
    };

    public static UpdateCityCommand ToCommand(this UpdateCityRequest request, int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        CountryId = request.CountryId,
        RegionId = request.RegionId,
        Name = request.Name,
        NameEn = request.NameEn,
        Code = request.Code,
        SortOrder = request.SortOrder,
        IsDeparturePoint = request.IsDeparturePoint,
        TimeZone = request.TimeZone,
        IataCode = request.IataCode,
        Coordinates = request.Coordinates
    };

    public static CreateResortCommand ToCommand(this CreateResortRequest request) => new()
    {
        CountryId = request.CountryId,
        Name = request.Name,
        NameEn = request.NameEn
    };

    public static UpdateResortCommand ToCommand(this UpdateResortRequest request, int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        CountryId = request.CountryId,
        Name = request.Name,
        NameEn = request.NameEn
    };
}

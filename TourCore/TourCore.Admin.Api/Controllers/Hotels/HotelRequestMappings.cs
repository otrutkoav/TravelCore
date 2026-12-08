using TourCore.Application.Hotels.Hotels.Commands;
using TourCore.Contracts.Hotels.Hotels;

namespace TourCore.Admin.Api.Controllers.Hotels;

internal static class HotelRequestMappings
{
    public static CreateHotelCommand ToCommand(this CreateHotelRequest request) => new()
    {
        CountryId = request.CountryId,
        CityId = request.CityId,
        ResortId = request.ResortId,
        CategoryId = request.CategoryId,
        Name = request.Name,
        NameEn = request.NameEn,
        Stars = request.Stars,
        Code = request.Code,
        Address = request.Address,
        Phone = request.Phone,
        Fax = request.Fax,
        Email = request.Email,
        Website = request.Website,
        Latitude = request.Latitude,
        Longitude = request.Longitude,
        IsCruise = request.IsCruise,
        SortOrder = request.SortOrder,
        Rank = request.Rank
    };

    public static UpdateHotelCommand ToCommand(this UpdateHotelRequest request, int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        CountryId = request.CountryId,
        CityId = request.CityId,
        ResortId = request.ResortId,
        CategoryId = request.CategoryId,
        Name = request.Name,
        NameEn = request.NameEn,
        Stars = request.Stars,
        Code = request.Code,
        Address = request.Address,
        Phone = request.Phone,
        Fax = request.Fax,
        Email = request.Email,
        Website = request.Website,
        Latitude = request.Latitude,
        Longitude = request.Longitude,
        IsCruise = request.IsCruise,
        SortOrder = request.SortOrder,
        Rank = request.Rank
    };
}

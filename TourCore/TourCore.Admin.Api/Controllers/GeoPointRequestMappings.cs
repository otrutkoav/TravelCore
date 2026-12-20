using TourCore.Application.Geography.GeoPointClasses.Commands;
using TourCore.Contracts.Geography.GeoPointClasses;
using TourCore.Application.Geography.GeoPoints.Commands;
using TourCore.Contracts.Geography.GeoPoints;

namespace TourCore.Admin.Api.Controllers;

internal static class GeoPointRequestMappings
{
    public static CreateGeoPointClassCommand ToCommand(this CreateGeoPointClassRequest request)
    {
        return new CreateGeoPointClassCommand
        {
            Name = request.Name,
            NameEn = request.NameEn
        };
    }

    public static UpdateGeoPointClassCommand ToCommand(this UpdateGeoPointClassRequest request, int id)
    {
        return new UpdateGeoPointClassCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            Name = request.Name,
            NameEn = request.NameEn
        };
    }

    public static CreateGeoPointCommand ToCommand(this CreateGeoPointRequest request)
    {
        return new CreateGeoPointCommand
        {
            ClassId = request.ClassId,
            CityId = request.CityId,
            Name = request.Name,
            NameEn = request.NameEn
        };
    }

    public static UpdateGeoPointCommand ToCommand(this UpdateGeoPointRequest request, int id)
    {
        return new UpdateGeoPointCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            ClassId = request.ClassId,
            CityId = request.CityId,
            Name = request.Name,
            NameEn = request.NameEn
        };
    }
}

using TourCore.Contracts.Geography.GeoPoints;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPoints.Mappings
{
    public static class GeoPointMappingExtensions
    {
        public static GeoPointDto ToDto(this GeoPoint entity)
        {
            return new GeoPointDto
            {
                Id = entity.Id,
                Revision = entity.Revision,
                ClassId = entity.ClassId,
                CityId = entity.CityId,
                Name = entity.Name,
                NameEn = entity.NameEn
            };
        }
    }
}

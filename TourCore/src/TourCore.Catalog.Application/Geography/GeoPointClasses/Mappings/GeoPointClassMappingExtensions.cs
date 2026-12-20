using TourCore.Contracts.Geography.GeoPointClasses;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPointClasses.Mappings
{
    public static class GeoPointClassMappingExtensions
    {
        public static GeoPointClassDto ToDto(this GeoPointClass entity)
        {
            return new GeoPointClassDto
            {
                Id = entity.Id,
                Revision = entity.Revision,

                Name = entity.Name,
                NameEn = entity.NameEn
            };
        }
    }
}

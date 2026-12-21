using TourCore.Domain.Services.Entities;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Application.Services.ServiceTypes.Mapping
{
    public static class ServiceTypeMappingExtensions
    {
        public static ServiceTypeDto ToDto(this ServiceType entity)
        {
            return new ServiceTypeDto
            {
                Id = entity.Id,
                Revision = entity.Revision,
                Name = entity.Name,
                NameEn = entity.NameEn,
                Code = entity.Code,
                IsDuration = entity.IsDuration,
                IsSystem = entity.IsSystem,
                StorageKind = (ServiceStorageKind)entity.StorageKind,
                RoutePointMode = (RoutePointMode)entity.RoutePointMode,
                IsRoute = entity.RoutePointMode != Domain.Services.Enums.RoutePointMode.None,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}

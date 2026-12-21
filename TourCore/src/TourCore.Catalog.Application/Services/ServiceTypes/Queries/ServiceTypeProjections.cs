using System;
using System.Linq.Expressions;
using TourCore.Contracts.Services.ServiceTypes;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceTypes.Queries
{
    internal static class ServiceTypeProjections
    {
        public static readonly Expression<Func<ServiceType, ServiceTypeListItemDto>> ListItem =
            x => new ServiceTypeListItemDto
            {
                Id = x.Id,
                Revision = x.Revision,
                Name = x.Name,
                NameEn = x.NameEn,
                Code = x.Code,
                IsDuration = x.IsDuration,
                IsSystem = x.IsSystem,
                StorageKind = (ServiceStorageKind)x.StorageKind,
                RoutePointMode = (RoutePointMode)x.RoutePointMode,
                IsRoute = x.RoutePointMode != Domain.Services.Enums.RoutePointMode.None
            };
    }
}

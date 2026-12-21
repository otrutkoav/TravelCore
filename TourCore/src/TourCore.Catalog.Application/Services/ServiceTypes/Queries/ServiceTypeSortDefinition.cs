using System;
using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceTypes.Queries
{
    internal static class ServiceTypeSortDefinition
    {
        public static readonly SortDefinition<ServiceType> Instance =
            new SortDefinition<ServiceType>(
                new SortExpression<ServiceType>[]
                {
                    new SortExpression<ServiceType, int>("id", x => x.Id),
                    new SortExpression<ServiceType, string>("name", x => x.Name),
                    new SortExpression<ServiceType, string>("nameEn", x => x.NameEn),
                    new SortExpression<ServiceType, string>("code", x => x.Code),
                    new SortExpression<ServiceType, bool>("isDuration", x => x.IsDuration),
                    new SortExpression<ServiceType, bool>("isSystem", x => x.IsSystem),
                    new SortExpression<ServiceType, Domain.Services.Enums.ServiceStorageKind>("storageKind", x => x.StorageKind),
                    new SortExpression<ServiceType, Domain.Services.Enums.RoutePointMode>("routePointMode", x => x.RoutePointMode),
                    new SortExpression<ServiceType, bool>("isRoute", x => x.RoutePointMode != Domain.Services.Enums.RoutePointMode.None)
                },
                (Expression<Func<ServiceType, string>>)(x => x.Name));
    }
}

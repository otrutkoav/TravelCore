using System;
using System.Linq.Expressions;
using TourCore.Contracts.Geography.GeoPointClasses;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPointClasses.Queries
{
    internal static class GeoPointClassProjections
    {
        public static readonly Expression<Func<GeoPointClass, GeoPointClassListItemDto>> ListItem =
            x => new GeoPointClassListItemDto
            {
                Id = x.Id,
                Revision = x.Revision,

                Name = x.Name,
                NameEn = x.NameEn
            };
    }
}

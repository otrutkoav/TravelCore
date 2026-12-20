using System;
using System.Linq.Expressions;
using TourCore.Contracts.Geography.GeoPoints;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPoints.Queries
{
    internal static class GeoPointProjections
    {
        public static readonly Expression<Func<GeoPoint, GeoPointListItemDto>> ListItem =
            x => new GeoPointListItemDto
            {
                Id = x.Id,
                Revision = x.Revision,
                ClassId = x.ClassId,
                CityId = x.CityId,
                ClassName = x.Class.Name,
                CityName = x.City.Name,
                CountryId = x.City.CountryId,
                Name = x.Name,
                NameEn = x.NameEn
            };
    }
}

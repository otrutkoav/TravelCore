using System;
using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPoints.Queries
{
    internal static class GeoPointSortDefinition
    {
        public static readonly SortDefinition<GeoPoint> Instance =
            new SortDefinition<GeoPoint>(
                new SortExpression<GeoPoint>[]
                {
                    new SortExpression<GeoPoint, int>("id", x => x.Id),
                    new SortExpression<GeoPoint, int>("countryId", x => x.City.CountryId),
                    new SortExpression<GeoPoint, int>("classId", x => x.ClassId),
                    new SortExpression<GeoPoint, int>("cityId", x => x.CityId),
                    new SortExpression<GeoPoint, string>("name", x => x.Name),
                    new SortExpression<GeoPoint, string>("nameEn", x => x.NameEn)
                },
                (Expression<Func<GeoPoint, string>>)(x => x.Name));
    }
}

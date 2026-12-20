using System;
using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Geography.Entities;

namespace TourCore.Application.Geography.GeoPointClasses.Queries
{
    internal static class GeoPointClassSortDefinition
    {
        public static readonly SortDefinition<GeoPointClass> Instance =
            new SortDefinition<GeoPointClass>(
                new SortExpression<GeoPointClass>[]
                {
                    new SortExpression<GeoPointClass, int>("id", x => x.Id),
                    new SortExpression<GeoPointClass, string>("name", x => x.Name),
                    new SortExpression<GeoPointClass, string>("nameEn", x => x.NameEn)
                },
                (Expression<Func<GeoPointClass, string>>)(x => x.Name));
    }
}

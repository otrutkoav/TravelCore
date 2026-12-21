using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceItems.Queries;

internal static class ServiceItemSortDefinition
{
    public static readonly SortDefinition<ServiceItem> Instance = new(
        new SortExpression<ServiceItem>[]
        {
            new SortExpression<ServiceItem, int>("id", x => x.Id),
            new SortExpression<ServiceItem, string>("name", x => x.Name),
            new SortExpression<ServiceItem, string>("nameEn", x => x.NameEn),
            new SortExpression<ServiceItem, int>("serviceTypeId", x => x.ServiceTypeId),
            new SortExpression<ServiceItem, string>("code", x => x.Code),
            new SortExpression<ServiceItem, int?>("countryId", x => x.CountryId ?? (int?)x.City.CountryId),
            new SortExpression<ServiceItem, int?>("cityId", x => x.CityId),
            new SortExpression<ServiceItem, TimeOnly?>("timeFrom", x => x.TimeFrom),
            new SortExpression<ServiceItem, TimeOnly?>("timeTo", x => x.TimeTo),
            new SortExpression<ServiceItem, int?>("endDayOffset", x => x.EndDayOffset),
            new SortExpression<ServiceItem, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<ServiceItem, string>>)(x => x.Name));
}

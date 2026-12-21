using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Excursions.Queries;

internal static class ExcursionSortDefinition
{
    public static readonly SortDefinition<Excursion> Instance = new(
        new SortExpression<Excursion>[]
        {
            new SortExpression<Excursion, int>("id", x => x.Id),
            new SortExpression<Excursion, string>("name", x => x.Name),
            new SortExpression<Excursion, string>("nameEn", x => x.NameEn),
            new SortExpression<Excursion, bool>("allowsWithoutTransport", x => x.AllowsWithoutTransport),
            new SortExpression<Excursion, string>("meetingPoint", x => x.MeetingPoint),
            new SortExpression<Excursion, string>("endPoint", x => x.EndPoint),
            new SortExpression<Excursion, string>("code", x => x.Code),
            new SortExpression<Excursion, int>("countryId", x => x.City.CountryId),
            new SortExpression<Excursion, int>("cityId", x => x.CityId),
            new SortExpression<Excursion, TimeOnly?>("timeFrom", x => x.TimeFrom),
            new SortExpression<Excursion, TimeOnly?>("timeTo", x => x.TimeTo),
            new SortExpression<Excursion, int?>("endDayOffset", x => x.EndDayOffset),
            new SortExpression<Excursion, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<Excursion, string>>)(x => x.Name));
}

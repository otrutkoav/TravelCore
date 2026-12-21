using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Queries;

internal static class PartnerSortDefinition
{
    public static readonly SortDefinition<Partner> Instance = new(
        new SortExpression<Partner>[]
        {
            new SortExpression<Partner, int>("id", x => x.Id),
            new SortExpression<Partner, string>("name", x => x.Name),
            new SortExpression<Partner, string>("nameEn", x => x.NameEn),
            new SortExpression<Partner, string>("fullName", x => x.FullName),
            new SortExpression<Partner, string>("code", x => x.Code),
            new SortExpression<Partner, int?>("cityId", x => x.CityId),
            new SortExpression<Partner, int?>("groupId", x => x.GroupId),
            new SortExpression<Partner, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<Partner, string>>)(x => x.Name));
}

using System.Linq.Expressions;
using TourCore.Application.Common.Queries;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Queries;

internal static class PartnerGroupSortDefinition
{
    public static readonly SortDefinition<PartnerGroup> Instance = new(
        new SortExpression<PartnerGroup>[]
        {
            new SortExpression<PartnerGroup, int>("id", x => x.Id),
            new SortExpression<PartnerGroup, string>("name", x => x.Name),
            new SortExpression<PartnerGroup, string>("nameEn", x => x.NameEn),
            new SortExpression<PartnerGroup, bool>("isDisabled", x => x.IsDisabled)
        },
        (Expression<Func<PartnerGroup, string>>)(x => x.Name));
}

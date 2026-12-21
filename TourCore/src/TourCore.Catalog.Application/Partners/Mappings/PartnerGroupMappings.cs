using System.Linq.Expressions;
using TourCore.Contracts.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Mappings;

internal static class PartnerGroupMappings
{
    public static readonly Expression<Func<PartnerGroup, PartnerGroupDto>> ListItem =
        x => new PartnerGroupDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            IsDisabled = x.IsDisabled
        };

    private static readonly Func<PartnerGroup, PartnerGroupDto> Map = ListItem.Compile();

    public static PartnerGroupDto ToDto(this PartnerGroup group)
    {
        return Map(group);
    }
}

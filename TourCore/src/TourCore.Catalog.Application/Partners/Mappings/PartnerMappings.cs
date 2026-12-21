using System.Linq.Expressions;
using TourCore.Contracts.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Mappings;

internal static class PartnerMappings
{
    public static readonly Expression<Func<Partner, PartnerListItemDto>> ListItem =
        x => new PartnerListItemDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            FullName = x.FullName,
            Code = x.Code,
            CityId = x.CityId,
            GroupId = x.GroupId,
            RoleCodes = x.Roles.OrderBy(role => role.RoleCode).Select(role => role.RoleCode).ToArray(),
            IsDisabled = x.IsDisabled,
            CityName = x.City == null ? null : x.City.Name,
            GroupName = x.Group == null ? null : x.Group.Name
        };

    public static PartnerDto ToDto(this Partner x)
    {
        return new PartnerDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            FullName = x.FullName,
            Code = x.Code,
            CityId = x.CityId,
            GroupId = x.GroupId,
            RoleCodes = x.Roles.OrderBy(role => role.RoleCode).Select(role => role.RoleCode).ToArray(),
            IsDisabled = x.IsDisabled
        };
    }
}

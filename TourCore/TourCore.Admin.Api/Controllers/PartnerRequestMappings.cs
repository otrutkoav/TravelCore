using TourCore.Application.Partners.Commands;
using TourCore.Contracts.Partners;

namespace TourCore.Admin.Api.Controllers;

internal static class PartnerRequestMappings
{
    public static CreatePartnerCommand ToCommand(this CreatePartnerRequest request)
    {
        return new CreatePartnerCommand
        {
            Name = request.Name,
            NameEn = request.NameEn,
            FullName = request.FullName,
            Code = request.Code,
            CityId = request.CityId,
            GroupId = request.GroupId,
            RoleCodes = request.RoleCodes,
            IsDisabled = request.IsDisabled
        };
    }

    public static UpdatePartnerCommand ToCommand(this UpdatePartnerRequest request, int id)
    {
        return new UpdatePartnerCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            Name = request.Name,
            NameEn = request.NameEn,
            FullName = request.FullName,
            Code = request.Code,
            CityId = request.CityId,
            GroupId = request.GroupId,
            RoleCodes = request.RoleCodes,
            IsDisabled = request.IsDisabled
        };
    }
}

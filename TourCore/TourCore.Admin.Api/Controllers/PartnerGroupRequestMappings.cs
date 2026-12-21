using TourCore.Application.Partners.Commands;
using TourCore.Contracts.Partners;

namespace TourCore.Admin.Api.Controllers;

internal static class PartnerGroupRequestMappings
{
    public static CreatePartnerGroupCommand ToCommand(this CreatePartnerGroupRequest request)
    {
        return new CreatePartnerGroupCommand
        {
            Name = request.Name,
            NameEn = request.NameEn,
            IsDisabled = request.IsDisabled
        };
    }

    public static UpdatePartnerGroupCommand ToCommand(this UpdatePartnerGroupRequest request, int id)
    {
        return new UpdatePartnerGroupCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            Name = request.Name,
            NameEn = request.NameEn,
            IsDisabled = request.IsDisabled
        };
    }
}

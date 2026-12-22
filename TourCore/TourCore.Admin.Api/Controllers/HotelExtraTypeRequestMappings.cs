using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Admin.Api.Controllers;

internal static class HotelExtraTypeRequestMappings
{
    public static CreateHotelExtraTypeCommand ToCommand(this CreateHotelExtraTypeRequest request)
    {
        var fields = new HotelExtraTypeFields
        {
            Name = request.Name,
            NameEn = request.NameEn,
            Code = request.Code,
            IsDisabled = request.IsDisabled
        };
        return new CreateHotelExtraTypeCommand(fields);
    }

    public static UpdateHotelExtraTypeCommand ToCommand(this UpdateHotelExtraTypeRequest request, int id)
    {
        var fields = new HotelExtraTypeFields
        {
            Name = request.Name,
            NameEn = request.NameEn,
            Code = request.Code,
            IsDisabled = request.IsDisabled
        };
        return new UpdateHotelExtraTypeCommand(id, request.Revision, fields);
    }
}

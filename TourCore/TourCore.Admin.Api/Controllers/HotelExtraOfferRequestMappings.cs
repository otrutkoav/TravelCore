using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Admin.Api.Controllers;

internal static class HotelExtraOfferRequestMappings
{
    public static CreateHotelExtraOfferCommand ToCommand(this CreateHotelExtraOfferRequest request)
    {
        var fields = new HotelExtraOfferFields
        {
            HotelId = request.HotelId,
            ExtraTypeId = request.ExtraTypeId,
            Description = request.Description,
            IsDisabled = request.IsDisabled
        };
        return new CreateHotelExtraOfferCommand(fields);
    }

    public static UpdateHotelExtraOfferCommand ToCommand(this UpdateHotelExtraOfferRequest request, int id)
    {
        var fields = new HotelExtraOfferFields
        {
            HotelId = request.HotelId,
            ExtraTypeId = request.ExtraTypeId,
            Description = request.Description,
            IsDisabled = request.IsDisabled
        };
        return new UpdateHotelExtraOfferCommand(id, request.Revision, fields);
    }
}

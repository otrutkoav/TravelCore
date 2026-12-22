using System.Linq.Expressions;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Mappings;

internal static class HotelExtraOfferMappings
{
    public static readonly Expression<Func<HotelExtraOffer, HotelExtraOfferDto>> Projection =
        x => new HotelExtraOfferDto
        {
            Id = x.Id,
            Revision = x.Revision,
            HotelId = x.HotelId,
            ExtraTypeId = x.ExtraTypeId,
            Description = x.Description,
            IsDisabled = x.IsDisabled,
            HotelName = x.Hotel.Name,
            ExtraTypeName = x.ExtraType.Name,
            IsAvailable = (!x.IsDisabled && !x.ExtraType.IsDisabled)
        };

    public static readonly Func<HotelExtraOffer, HotelExtraOfferDto> ToDto = Projection.Compile();
}

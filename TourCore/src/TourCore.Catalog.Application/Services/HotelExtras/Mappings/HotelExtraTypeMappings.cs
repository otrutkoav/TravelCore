using System.Linq.Expressions;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.HotelExtras.Mappings;

internal static class HotelExtraTypeMappings
{
    public static readonly Expression<Func<HotelExtraType, HotelExtraTypeDto>> Projection =
        x => new HotelExtraTypeDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            Code = x.Code,
            IsDisabled = x.IsDisabled
        };

    public static readonly Func<HotelExtraType, HotelExtraTypeDto> ToDto = Projection.Compile();
}

using System.Linq.Expressions;
using TourCore.Contracts.Services.ServiceItems;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.ServiceItems.Mappings;

internal static class ServiceItemMappings
{
    public static readonly Expression<Func<ServiceItem, ServiceItemDto>> ListItem =
        x => new ServiceItemDto
        {
            Id = x.Id,
            Revision = x.Revision,
            ServiceTypeId = x.ServiceTypeId,
            Code = x.Code,
            CountryId = x.City == null ? x.CountryId : x.City.CountryId,
            CityName = x.City == null ? null : x.City.Name,
            CountryName = x.City == null
                ? (x.Country == null ? null : x.Country.Name)
                : (x.City.Country == null ? null : x.City.Country.Name),
            CityId = x.CityId,
            TimeFrom = x.TimeFrom,
            TimeTo = x.TimeTo,
            EndDayOffset = x.EndDayOffset,
            Name = x.Name,
            NameEn = x.NameEn,
            IsDisabled = x.IsDisabled
        };

    private static readonly Func<ServiceItem, ServiceItemDto> Map = ListItem.Compile();

    public static ServiceItemDto ToDto(this ServiceItem item)
    {
        return Map(item);
    }
}

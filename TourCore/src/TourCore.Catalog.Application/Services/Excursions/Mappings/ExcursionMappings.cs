using System.Linq.Expressions;
using TourCore.Domain.Geography.Entities;
using TourCore.Contracts.Services.Excursions;
using TourCore.Domain.Services.Entities;

namespace TourCore.Application.Services.Excursions.Mappings;

internal static class ExcursionMappings
{
    public static readonly Expression<Func<Excursion, ExcursionListItemDto>> ListItem =
        x => new ExcursionListItemDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            Code = x.Code,
            CityId = x.CityId,
            CityName = x.City.Name,
            CountryId = x.City.CountryId,
            TimeFrom = x.TimeFrom,
            TimeTo = x.TimeTo,
            EndDayOffset = x.EndDayOffset,
            MeetingPoint = x.MeetingPoint,
            EndPoint = x.EndPoint,
            AllowsWithoutTransport = x.AllowsWithoutTransport,
            IsDisabled = x.IsDisabled
        };

    public static ExcursionDto ToDto(this Excursion x, City city)
    {
        return new ExcursionDto
        {
            Id = x.Id,
            Revision = x.Revision,
            Name = x.Name,
            NameEn = x.NameEn,
            Code = x.Code,
            CityId = x.CityId,
            CityName = city.Name,
            CountryId = city.CountryId,
            TimeFrom = x.TimeFrom,
            TimeTo = x.TimeTo,
            EndDayOffset = x.EndDayOffset,
            MeetingPoint = x.MeetingPoint,
            EndPoint = x.EndPoint,
            AllowsWithoutTransport = x.AllowsWithoutTransport,
            IsDisabled = x.IsDisabled,
            Description = x.Description,
            StartHotelIds = x.StartHotels.Select(link => link.HotelId).Order().ToArray(),
            TransportIds = x.Transports.Select(link => link.TransportId).Order().ToArray()
        };
    }
}

using TourCore.Application.Services.Excursions.Commands;
using TourCore.Contracts.Services.Excursions;

namespace TourCore.Admin.Api.Controllers;

internal static class ExcursionRequestMappings
{
    public static CreateExcursionCommand ToCommand(this CreateExcursionRequest request)
    {
        return new CreateExcursionCommand
        {
            MeetingPoint = request.MeetingPoint,
            EndPoint = request.EndPoint,
            Description = request.Description,
            AllowsWithoutTransport = request.AllowsWithoutTransport,
            TransportIds = request.TransportIds,
            StartHotelIds = request.StartHotelIds,
            Code = request.Code,
            CountryId = request.CountryId,
            CityId = request.CityId,
            TimeFrom = request.TimeFrom,
            TimeTo = request.TimeTo,
            EndDayOffset = request.EndDayOffset,
            Name = request.Name,
            NameEn = request.NameEn,
            IsDisabled = request.IsDisabled
        };
    }

    public static UpdateExcursionCommand ToCommand(this UpdateExcursionRequest request, int id)
    {
        return new UpdateExcursionCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            MeetingPoint = request.MeetingPoint,
            EndPoint = request.EndPoint,
            Description = request.Description,
            AllowsWithoutTransport = request.AllowsWithoutTransport,
            TransportIds = request.TransportIds,
            StartHotelIds = request.StartHotelIds,
            Code = request.Code,
            CountryId = request.CountryId,
            CityId = request.CityId,
            TimeFrom = request.TimeFrom,
            TimeTo = request.TimeTo,
            EndDayOffset = request.EndDayOffset,
            Name = request.Name,
            NameEn = request.NameEn,
            IsDisabled = request.IsDisabled
        };
    }
}

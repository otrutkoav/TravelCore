using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Contracts.Services.ServiceItems;

namespace TourCore.Admin.Api.Controllers;

internal static class ServiceItemRequestMappings
{
    public static CreateServiceItemCommand ToCommand(this CreateServiceItemRequest request)
    {
        return new CreateServiceItemCommand
        {
            ServiceTypeId = request.ServiceTypeId,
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

    public static UpdateServiceItemCommand ToCommand(this UpdateServiceItemRequest request, int id)
    {
        return new UpdateServiceItemCommand
        {
            Id = id,
            ExpectedRevision = request.Revision,
            ServiceTypeId = request.ServiceTypeId,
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

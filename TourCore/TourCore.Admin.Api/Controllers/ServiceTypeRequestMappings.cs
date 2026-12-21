using TourCore.Application.Services.ServiceTypes.Commands;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Admin.Api.Controllers;
internal static class ServiceTypeRequestMappings
{
    public static CreateServiceTypeCommand ToCommand(this CreateServiceTypeRequest x) => new()
    {
        Name = x.Name,
        NameEn = x.NameEn,
        Code = x.Code,
        IsDuration = x.IsDuration,
        IsRoute = x.IsRoute,
        RoutePointMode = x.RoutePointMode
    };
    public static UpdateServiceTypeCommand ToCommand(this UpdateServiceTypeRequest x, int id) => new()
    {
        Id = id,
        ExpectedRevision = x.Revision,
        Name = x.Name,
        NameEn = x.NameEn,
        Code = x.Code,
        IsDuration = x.IsDuration,
        IsRoute = x.IsRoute,
        RoutePointMode = x.RoutePointMode
    };
}

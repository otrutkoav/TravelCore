using TourCore.Application.Services.Visas.Commands;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Admin.Api.Controllers;

internal static class VisaDeadlineRequestMappings
{
    public static CreateVisaDeadlineCommand ToCommand(this CreateVisaDeadlineRequest request)
    {
        var fields = new VisaDeadlineFields
        {
            ServiceItemId = request.ServiceItemId,
            CityId = request.CityId,
            ArrivalDate = request.ArrivalDate,
            SubmissionDate = request.SubmissionDate,
            IsDisabled = request.IsDisabled
        };
        return new CreateVisaDeadlineCommand(fields);
    }

    public static UpdateVisaDeadlineCommand ToCommand(this UpdateVisaDeadlineRequest request, int id)
    {
        var fields = new VisaDeadlineFields
        {
            ServiceItemId = request.ServiceItemId,
            CityId = request.CityId,
            ArrivalDate = request.ArrivalDate,
            SubmissionDate = request.SubmissionDate,
            IsDisabled = request.IsDisabled
        };
        return new UpdateVisaDeadlineCommand(id, request.Revision, fields);
    }
}

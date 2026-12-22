using TourCore.Application.Services.Visas.Commands;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Admin.Api.Controllers;

internal static class VisaDocumentRequestMappings
{
    public static CreateVisaDocumentCommand ToCommand(this CreateVisaDocumentRequest request)
    {
        var fields = new VisaDocumentFields
        {
            Name = request.Name,
            Description = request.Description,
            CountryIds = request.CountryIds,
            IsDisabled = request.IsDisabled
        };
        return new CreateVisaDocumentCommand(fields);
    }

    public static UpdateVisaDocumentCommand ToCommand(this UpdateVisaDocumentRequest request, int id)
    {
        var fields = new VisaDocumentFields
        {
            Name = request.Name,
            Description = request.Description,
            CountryIds = request.CountryIds,
            IsDisabled = request.IsDisabled
        };
        return new UpdateVisaDocumentCommand(id, request.Revision, fields);
    }
}

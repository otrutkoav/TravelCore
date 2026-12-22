using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Admin.Api.Controllers;

internal static class ServiceOptionRequestMappings
{
    public static SaveParametersCommand ToCommand(this SaveServiceParametersRequest request, int id)
    {
        return new SaveParametersCommand(id, request.Revision, request.Parameters);
    }

    public static ResolveVariantCommand ToCommand(this ResolveVariantRequest request, int id)
    {
        return new ResolveVariantCommand(id, request.ServiceTypeId, request.Revision, request.Values);
    }

    public static SetVariantStateCommand ToCommand(this VariantStateRequest request, int id, int variantId)
    {
        return new SetVariantStateCommand(id, variantId, request.ServiceTypeId, request.Revision, request.IsDisabled);
    }

    public static SaveInsuranceCoverageCommand ToCommand(this SaveInsuranceCoverageRequest request, int id, int variantId)
    {
        return new SaveInsuranceCoverageCommand(id, variantId, request.Revision, request.Coverage);
    }
}

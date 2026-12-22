using TourCore.Application.Common.Errors;

namespace TourCore.Application.Common.Validation;

internal static class CatalogWriteValidation
{
    internal static Dictionary<string, string[]> ValidateRevision(int? id, long? expectedRevision, bool? disabled)
    {
        var errors = new Dictionary<string, string[]>();
        if (id is <= 0)
            errors["Id"] = [ErrorCode.GreaterThanZero];
        if (id.HasValue && expectedRevision is null or <= 0)
            errors["Revision"] = [ErrorCode.GreaterThanZero];
        if (id.HasValue && !disabled.HasValue)
            errors["IsDisabled"] = [ErrorCode.Required];
        return errors;
    }
}

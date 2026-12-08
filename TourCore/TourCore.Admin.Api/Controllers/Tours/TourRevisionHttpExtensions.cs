using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace TourCore.Admin.Api.Controllers.Tours;

internal static class TourRevisionHttpExtensions
{
    public const string ResponseHeaderName = "X-Tour-Revision";

    public static void SetNextTourRevision(this ControllerBase controller, long expectedRevision)
    {
        controller.Response.Headers[ResponseHeaderName] =
            checked(expectedRevision + 1).ToString(CultureInfo.InvariantCulture);
    }
}

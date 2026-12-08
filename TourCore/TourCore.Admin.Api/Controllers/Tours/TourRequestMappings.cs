using TourCore.Application.Tours;
using TourCore.Contracts.Tours;
using ApplicationSortDirection = TourCore.Application.Common.Queries.SortDirection;

namespace TourCore.Admin.Api.Controllers.Tours;

internal static class TourRequestMappings
{
    public static GetToursQuery ToQuery(this GetToursRequest request) => new()
    {
        Search = request.Search,
        Status = request.Status,
        CurrencyId = request.CurrencyId,
        Page = request.Page,
        PageSize = request.PageSize,
        SortBy = request.SortBy,
        SortDirection = (ApplicationSortDirection)request.SortDirection
    };

    public static GetTourTypesQuery ToQuery(this GetTourTypesRequest request) => new()
    {
        Search = request.Search,
        ParentId = request.ParentId,
        RootOnly = request.RootOnly,
        Page = request.Page,
        PageSize = request.PageSize,
        SortBy = request.SortBy,
        SortDirection = (ApplicationSortDirection)request.SortDirection
    };

    public static CreateTourTypeCommand ToCommand(this CreateTourTypeRequest request) => new()
    {
        Name = request.Name,
        ParentId = request.ParentId
    };

    public static UpdateTourTypeCommand ToCommand(
        this UpdateTourTypeRequest request,
        int id) => new()
    {
        Id = id,
        Name = request.Name,
        ParentId = request.ParentId
    };

    public static CreateTourCommand ToCommand(this CreateTourRequest request) => new()
    {
        Name = request.Name,
        CurrencyId = request.CurrencyId,
        DateMode = request.DateMode,
        AvailableDateFrom = request.AvailableDateFrom,
        AvailableDateTo = request.AvailableDateTo,
        AvailableDates = request.AvailableDates ?? [],
        TourTypeIds = request.TourTypeIds ?? [],
        DescriptionUrl = request.DescriptionUrl,
        DescriptionHtml = request.DescriptionHtml,
        BookingConditionsHtml = request.BookingConditionsHtml
    };

    public static UpdateTourCommand ToCommand(
        this UpdateTourRequest request,
        int id) => new()
    {
        Id = id,
        ExpectedRevision = request.Revision,
        Name = request.Name,
        Status = request.Status,
        CurrencyId = request.CurrencyId,
        DateMode = request.DateMode,
        AvailableDateFrom = request.AvailableDateFrom,
        AvailableDateTo = request.AvailableDateTo,
        AvailableDates = request.AvailableDates ?? [],
        TourTypeIds = request.TourTypeIds ?? [],
        DescriptionUrl = request.DescriptionUrl,
        DescriptionHtml = request.DescriptionHtml,
        BookingConditionsHtml = request.BookingConditionsHtml
    };
}

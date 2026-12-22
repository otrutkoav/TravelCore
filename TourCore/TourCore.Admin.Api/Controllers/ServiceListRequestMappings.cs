using TourCore.Application.Common.Queries;
using TourCore.Application.Services.Excursions.Queries;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Application.Services.ServiceItems.Queries;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Excursions;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Contracts.Services.ServiceItems;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Admin.Api.Controllers;

internal static class ServiceListRequestMappings
{
    public static GetVisaDocumentsQuery ToQuery(this GetVisaDocumentsRequest request)
    {
        var filter = request.Filter ?? new VisaDocumentFilterRequest();
        return ApplyPage(request, new GetVisaDocumentsQuery
        {
            Filter = new VisaDocumentFilter
            {
                Search = filter.Search,
                CountryId = filter.CountryId,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetVisaDeadlinesQuery ToQuery(this GetVisaDeadlinesRequest request)
    {
        var filter = request.Filter ?? new VisaDeadlineFilterRequest();
        return ApplyPage(request, new GetVisaDeadlinesQuery
        {
            Filter = new VisaDeadlineFilter
            {
                ServiceItemId = filter.ServiceItemId,
                CityId = filter.CityId,
                ArrivalDate = filter.ArrivalDate,
                SubmissionDate = filter.SubmissionDate,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetHotelExtraTypesQuery ToQuery(this GetHotelExtraTypesRequest request)
    {
        var filter = request.Filter ?? new HotelExtraTypeFilterRequest();
        return ApplyPage(request, new GetHotelExtraTypesQuery
        {
            Filter = new HotelExtraTypeFilter
            {
                Search = filter.Search,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetHotelExtraOffersQuery ToQuery(this GetHotelExtraOffersRequest request)
    {
        var filter = request.Filter ?? new HotelExtraOfferFilterRequest();
        return ApplyPage(request, new GetHotelExtraOffersQuery
        {
            Filter = new HotelExtraOfferFilter
            {
                Search = filter.Search,
                CountryId = filter.CountryId,
                CityId = filter.CityId,
                HotelId = filter.HotelId,
                ExtraTypeId = filter.ExtraTypeId,
                IsAvailable = filter.IsAvailable,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetServiceItemsQuery ToQuery(this GetServiceItemsRequest request)
    {
        var filter = request.Filter ?? new ServiceItemListFilterRequest();
        return ApplyPage(request, new GetServiceItemsQuery
        {
            Filter = new ServiceItemListFilter
            {
                Search = filter.Search,
                ServiceTypeId = filter.ServiceTypeId,
                CountryId = filter.CountryId,
                CityId = filter.CityId,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetExcursionsQuery ToQuery(this GetExcursionsRequest request)
    {
        var filter = request.Filter ?? new ExcursionListFilterRequest();
        return ApplyPage(request, new GetExcursionsQuery
        {
            Filter = new ExcursionListFilter
            {
                Search = filter.Search,
                StartHotelId = filter.StartHotelId,
                TransportId = filter.TransportId,
                AllowsWithoutTransport = filter.AllowsWithoutTransport,
                CountryId = filter.CountryId,
                CityId = filter.CityId,
                IsDisabled = filter.IsDisabled
            }
        });
    }

    public static GetServiceVariantsQuery ToQuery(this GetServiceVariantsRequest request, int itemId)
    {
        var filter = request.Filter ?? new ServiceVariantFilterRequest();
        return ApplyPage(request, new GetServiceVariantsQuery
        {
            ServiceItemId = itemId,
            Filter = new ServiceVariantFilter
            {
                IsDisabled = filter.IsDisabled,
                ValueId = filter.ValueId
            }
        });
    }

    private static TQuery ApplyPage<TQuery>(CatalogListRequest request, TQuery query) where TQuery : PagedQuery
    {
        query.Page = request.Page;
        query.PageSize = request.PageSize;
        query.SortBy = request.SortBy;
        query.SortDirection = (SortDirection)request.SortDirection;
        return query;
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TourCore.Search.Application;
using TourCore.Search.Contracts;
using TourCore.Search.Api;

namespace TourCore.Search.Api.Controllers;

/// <summary>Поиск полностью рассчитанных предложений туров.</summary>
[ApiController, Route("api/search/tours"), AllowAnonymous]
[EnableRateLimiting(SearchRateLimitPolicies.Search)]
public sealed class TourSearchController(TourSearchService service) : ControllerBase
{
    /// <summary>Найти предложения, для которых рассчитаны все обязательные услуги.</summary>
    /// <remarks>Пустые TourIds и TourTypeIds означают все значения. В Destination.Countries каждая страна содержит собственный CityIds; пустой CityIds означает все города только этой страны. Для поиска туров без авиаперелёта, ЖД и автобусного переезда используйте Departure.IncludeToursWithoutRouteServices.</remarks>
    [HttpPost]
    [ProducesResponseType<TourSearchResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<SearchErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TourSearchResponse>> Search([FromBody] TourSearchRequest request, CancellationToken ct)
        => Ok(await service.SearchAsync(request, ct));
}

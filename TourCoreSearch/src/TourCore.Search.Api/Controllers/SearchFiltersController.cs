using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TourCore.Search.Application;
using TourCore.Search.Contracts;
using TourCore.Search.Api;

namespace TourCore.Search.Api.Controllers;

/// <summary>Публичные справочники формы поиска.</summary>
[ApiController, Route("api/search/filters"), AllowAnonymous]
[EnableRateLimiting(SearchRateLimitPolicies.Filters)]
public sealed class SearchFiltersController(ISearchDataGateway gateway) : ControllerBase
{
    /// <summary>Получить города отправления, страны, города выбранных стран, типы и опубликованные туры.</summary>
    [HttpGet]
    [ProducesResponseType<SearchFiltersResponse>(StatusCodes.Status200OK)]
    public async Task<SearchFiltersResponse> Get([FromQuery] int[] countryIds, CancellationToken ct)
    {
        SearchFilterRequestValidator.Validate(countryIds ?? []);
        var source = await gateway.LoadFiltersAsync(countryIds ?? [], ct);
        static SearchFilterItem Convert(NamedSnapshot value) => new() { Id = value.Id, Name = value.Name, Code = value.Code, CountryId = value.CountryId, ParentId = value.ParentId };
        return new SearchFiltersResponse
        {
            DepartureCities = source.DepartureCities.Select(Convert).ToArray(), Countries = source.Countries.Select(Convert).ToArray(),
            DestinationCities = source.DestinationCities.Select(Convert).ToArray(), TourTypes = source.TourTypes.Select(Convert).ToArray(), Tours = source.Tours.Select(Convert).ToArray()
        };
    }
}

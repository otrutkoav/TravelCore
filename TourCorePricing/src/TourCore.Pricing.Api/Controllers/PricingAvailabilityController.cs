using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourCore.Pricing.Api.Infrastructure;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Contracts.Availability;

namespace TourCore.Pricing.Api.Controllers;

/// <summary>Компактные наборы справочных значений, для которых в пакете существуют цены.</summary>
[ApiController]
[Route("api/pricing/packages/{pricePackageId:int}/availability")]
[Authorize(Policy = PricingAuthorizationPolicies.Read)]
public sealed class PricingAvailabilityController(IPricingAvailabilityQuery query) : ControllerBase
{
    [HttpGet("flights")]
    public async Task<ActionResult<FlightPriceAvailabilityDto>> Flights(int pricePackageId, CancellationToken ct) =>
        Ok(await query.GetFlightsAsync(pricePackageId, ct));

    [HttpGet("hotels")]
    public async Task<ActionResult<HotelPriceAvailabilityDto>> Hotels(int pricePackageId, CancellationToken ct) =>
        Ok(await query.GetHotelsAsync(pricePackageId, ct));
}

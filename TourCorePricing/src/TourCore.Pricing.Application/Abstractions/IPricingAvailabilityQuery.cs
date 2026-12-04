using TourCore.Pricing.Contracts.Availability;

namespace TourCore.Pricing.Application.Abstractions;

public interface IPricingAvailabilityQuery
{
    Task<FlightPriceAvailabilityDto> GetFlightsAsync(int pricePackageId, CancellationToken cancellationToken);
    Task<HotelPriceAvailabilityDto> GetHotelsAsync(int pricePackageId, CancellationToken cancellationToken);
}

using Microsoft.EntityFrameworkCore;
using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Contracts.Availability;
using TourCore.Pricing.Domain.PriceBlocks;

namespace TourCore.Pricing.Infrastructure.Postgres.Persistence;

internal sealed class PricingAvailabilityQuery(PricingDbContext db) : IPricingAvailabilityQuery
{
    public async Task<FlightPriceAvailabilityDto> GetFlightsAsync(int pricePackageId, CancellationToken ct)
    {
        var query = from price in db.FlightPrices.AsNoTracking()
                    join block in db.PriceBlocks.AsNoTracking() on price.PriceBlockId equals block.Id
                    where block.PricePackageId == pricePackageId && block.ServiceTypeId == 1
                        && (block.State == CostOfferState.Activated || block.State == CostOfferState.ActivatedForNetto)
                    select new { price.CharterId, price.AirClassId };
        var rows = await query.Distinct().ToArrayAsync(ct);
        return new FlightPriceAvailabilityDto
        {
            PricePackageId = pricePackageId,
            CharterIds = rows.Select(x => x.CharterId).Distinct().OrderBy(x => x).ToArray(),
            AirClassIds = rows.Select(x => x.AirClassId).Distinct().OrderBy(x => x).ToArray()
        };
    }

    public async Task<HotelPriceAvailabilityDto> GetHotelsAsync(int pricePackageId, CancellationToken ct)
    {
        var query = from rule in db.HotelPriceRules.AsNoTracking()
                    join block in db.PriceBlocks.AsNoTracking() on rule.PriceBlockId equals block.Id
                    where block.PricePackageId == pricePackageId && block.ServiceTypeId == 3
                        && (block.State == CostOfferState.Activated || block.State == CostOfferState.ActivatedForNetto)
                    select new
                    {
                        rule.HotelId, rule.RoomTypeId, rule.RoomCategoryId,
                        rule.AccommodationTypeId, rule.MealTypeId
                    };
        var rows = await query.Distinct().ToArrayAsync(ct);
        return new HotelPriceAvailabilityDto
        {
            PricePackageId = pricePackageId,
            HotelIds = rows.Select(x => x.HotelId).Distinct().OrderBy(x => x).ToArray(),
            RoomTypeIds = rows.Select(x => x.RoomTypeId).Distinct().OrderBy(x => x).ToArray(),
            RoomCategoryIds = rows.Select(x => x.RoomCategoryId).Distinct().OrderBy(x => x).ToArray(),
            AccommodationTypeIds = rows.Where(x => x.AccommodationTypeId.HasValue).Select(x => x.AccommodationTypeId!.Value).Distinct().OrderBy(x => x).ToArray(),
            MealTypeIds = rows.Where(x => x.MealTypeId.HasValue).Select(x => x.MealTypeId!.Value).Distinct().OrderBy(x => x).ToArray()
        };
    }
}

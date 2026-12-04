using Microsoft.EntityFrameworkCore;
using TourCore.Product.Application.Abstractions.Catalog;

namespace TourCore.Infrastructure.Postgres.Persistence;

public sealed class ProductCatalogReferences(TourCoreDbContext dbContext)
    : IProductCatalogReferences
{
    public Task<bool> CurrencyExistsAsync(int currencyId, CancellationToken cancellationToken) =>
        dbContext.Rates.AnyAsync(rate => rate.Id == currencyId, cancellationToken);

    public Task<bool> ServiceTypeExistsAsync(int serviceTypeId, CancellationToken cancellationToken) =>
        dbContext.ServiceTypes.AnyAsync(serviceType => serviceType.Id == serviceTypeId, cancellationToken);

    public Task<bool> CountriesExistAsync(
        IReadOnlyCollection<int> countryIds,
        CancellationToken cancellationToken) =>
        ContainsAllAsync(dbContext.Countries.Select(x => x.Id), countryIds, cancellationToken);

    public async Task<bool> CitiesBelongToCountriesAsync(
        IReadOnlyCollection<int> cityIds,
        IReadOnlyCollection<int> countryIds,
        CancellationToken cancellationToken)
    {
        var cities = Distinct(cityIds);
        var countries = Distinct(countryIds);
        return await dbContext.Cities.CountAsync(
            city => cities.Contains(city.Id) && countries.Contains(city.CountryId),
            cancellationToken) == cities.Length;
    }

    public async Task<bool> BusTransfersMatchRouteAsync(
        IReadOnlyCollection<int> busTransferIds,
        IReadOnlyCollection<int> departureCountryIds,
        IReadOnlyCollection<int> departureCityIds,
        IReadOnlyCollection<int> arrivalCountryIds,
        IReadOnlyCollection<int> arrivalCityIds,
        CancellationToken cancellationToken)
    {
        var transfers = Distinct(busTransferIds);
        var departureCountries = Distinct(departureCountryIds);
        var departureCities = Distinct(departureCityIds);
        var arrivalCountries = Distinct(arrivalCountryIds);
        var arrivalCities = Distinct(arrivalCityIds);
        return await dbContext.BusTransfers.CountAsync(
            transfer => transfers.Contains(transfer.Id)
                && departureCountries.Contains(transfer.CountryFromId)
                && departureCities.Contains(transfer.CityFromId)
                && arrivalCountries.Contains(transfer.CountryToId)
                && arrivalCities.Contains(transfer.CityToId),
            cancellationToken) == transfers.Length;
    }

    public async Task<bool> BusTransferPointsBelongToTransfersAsync(
        IReadOnlyCollection<int> boardingPointIds,
        IReadOnlyCollection<int> busTransferIds,
        CancellationToken cancellationToken)
    {
        var points = Distinct(boardingPointIds);
        if (points.Length == 0)
            return true;
        var transfers = Distinct(busTransferIds);
        return await dbContext.BusTransferPoints.CountAsync(
            point => points.Contains(point.Id) && transfers.Contains(point.BusTransferId),
            cancellationToken) == points.Length;
    }

    public async Task<bool> RailwayTransfersMatchRouteAsync(
        IReadOnlyCollection<int> railwayTransferIds,
        IReadOnlyCollection<int> departureCountryIds,
        IReadOnlyCollection<int> departureCityIds,
        IReadOnlyCollection<int> arrivalCountryIds,
        IReadOnlyCollection<int> arrivalCityIds,
        CancellationToken cancellationToken)
    {
        var transfers = Distinct(railwayTransferIds);
        var departureCountries = Distinct(departureCountryIds);
        var departureCities = Distinct(departureCityIds);
        var arrivalCountries = Distinct(arrivalCountryIds);
        var arrivalCities = Distinct(arrivalCityIds);
        return await dbContext.RailwayTransfers.CountAsync(
            transfer => transfers.Contains(transfer.Id)
                && departureCountries.Contains(transfer.CountryFromId)
                && departureCities.Contains(transfer.CityFromId)
                && arrivalCountries.Contains(transfer.CountryToId)
                && arrivalCities.Contains(transfer.CityToId),
            cancellationToken) == transfers.Length;
    }

    public Task<bool> TransportsExistAsync(
        IReadOnlyCollection<int> transportIds,
        CancellationToken cancellationToken) =>
        ContainsAllAsync(dbContext.Transports.Select(x => x.Id), transportIds, cancellationToken);

    private static async Task<bool> ContainsAllAsync(
        IQueryable<int> source,
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        var values = Distinct(ids);
        if (values.Length == 0)
            return true;
        return await source.CountAsync(id => values.Contains(id), cancellationToken) == values.Length;
    }

    private static int[] Distinct(IReadOnlyCollection<int> ids) => ids.Distinct().ToArray();
}

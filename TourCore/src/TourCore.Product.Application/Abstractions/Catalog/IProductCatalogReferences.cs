using System.Threading;
using System.Threading.Tasks;

namespace TourCore.Product.Application.Abstractions.Catalog;

/// <summary>
/// Product-owned port for validating identifiers managed by Catalog.
/// The Product application does not depend on Catalog repositories or entities.
/// </summary>
public interface IProductCatalogReferences
{
    Task<bool> CurrencyExistsAsync(int currencyId, CancellationToken cancellationToken);
    Task<bool> ServiceTypeExistsAsync(int serviceTypeId, CancellationToken cancellationToken);
    Task<bool> CountriesExistAsync(
        IReadOnlyCollection<int> countryIds,
        CancellationToken cancellationToken);
    Task<bool> CitiesBelongToCountriesAsync(
        IReadOnlyCollection<int> cityIds,
        IReadOnlyCollection<int> countryIds,
        CancellationToken cancellationToken);
    Task<bool> BusTransfersMatchRouteAsync(
        IReadOnlyCollection<int> busTransferIds,
        IReadOnlyCollection<int> departureCountryIds,
        IReadOnlyCollection<int> departureCityIds,
        IReadOnlyCollection<int> arrivalCountryIds,
        IReadOnlyCollection<int> arrivalCityIds,
        CancellationToken cancellationToken);
    Task<bool> BusTransferPointsBelongToTransfersAsync(
        IReadOnlyCollection<int> boardingPointIds,
        IReadOnlyCollection<int> busTransferIds,
        CancellationToken cancellationToken);
    Task<bool> RailwayTransfersMatchRouteAsync(
        IReadOnlyCollection<int> railwayTransferIds,
        IReadOnlyCollection<int> departureCountryIds,
        IReadOnlyCollection<int> departureCityIds,
        IReadOnlyCollection<int> arrivalCountryIds,
        IReadOnlyCollection<int> arrivalCityIds,
        CancellationToken cancellationToken);
    Task<bool> TransportsExistAsync(
        IReadOnlyCollection<int> transportIds,
        CancellationToken cancellationToken);
}

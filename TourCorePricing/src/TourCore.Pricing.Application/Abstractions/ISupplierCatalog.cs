namespace TourCore.Pricing.Application.Abstractions;

public enum SupplierStatus
{
    Missing,
    Archived,
    NotSupplier,
    Active
}

public interface ISupplierCatalog
{
    Task<SupplierStatus> GetStatusAsync(int partnerId, CancellationToken cancellationToken);
}

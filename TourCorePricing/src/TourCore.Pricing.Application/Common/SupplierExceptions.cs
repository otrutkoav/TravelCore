namespace TourCore.Pricing.Application.Common;

public sealed class SupplierUnavailableException : ApplicationExceptionBase
{
    public SupplierUnavailableException()
        : base("Не удалось проверить поставщика. Повторите попытку позже.", "supplier_catalog_unavailable")
    {
    }
}

public sealed class SupplierChangeConflictException : ApplicationExceptionBase
{
    public SupplierChangeConflictException()
        : base("Поставщика можно изменить только в пустом новом блоке до первой активации. Обновите список или создайте новый блок.", "price_block_supplier_locked")
    {
    }
}

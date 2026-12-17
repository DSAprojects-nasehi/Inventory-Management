namespace InventoryManagement.Application.Exceptions;

public sealed class DuplicateProductSkuException : Exception
{
    public string Sku { get; }

    public DuplicateProductSkuException(string sku)
        : base($"A product with SKU '{sku}' already exists.")
    {
        Sku = sku;
    }
}
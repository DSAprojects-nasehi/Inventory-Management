namespace InventoryManagement.Application.Exceptions;

public sealed class InventoryNotFoundException : Exception
{
    public Guid ProductId { get; }

    public InventoryNotFoundException(Guid productId)
        : base($"Inventory for product with ID '{productId}' was not found.")
    {
        ProductId = productId;
    }
}
namespace InventoryManagement.Domain.Exceptions;

public sealed class InsufficientStockException : InvalidOperationException
{
    public InsufficientStockException()
        : base("Insufficient stock available.")
    {
    }
}
namespace InventoryManagement.Application.Exceptions;

public sealed class StockMovementNotFoundException : Exception
{
    public Guid MovementId { get; }

    public StockMovementNotFoundException(Guid movementId)
        : base($"Stock movement with ID '{movementId}' was not found.")
    {
        MovementId = movementId;
    }
}
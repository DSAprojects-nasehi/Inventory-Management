namespace InventoryManagement.Application.Exceptions;

public sealed class StockMovementAlreadyReversedException : Exception
{
    public Guid OriginalMovementId { get; }

    public StockMovementAlreadyReversedException(Guid originalMovementId)
        : base($"Stock movement with ID '{originalMovementId}' has already been reversed.")
    {
        OriginalMovementId = originalMovementId;
    }
}
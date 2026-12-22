namespace InventoryManagement.Application.DTOs.StockMovements;

public sealed class StockReversalRequest
{
    public Guid OriginalMovementId { get; }
    public string Reason { get; }
    public Guid PerformedBy { get; }

    public StockReversalRequest(
        Guid originalMovementId,
        string reason,
        Guid performedBy)
    {
        OriginalMovementId = originalMovementId;
        Reason = reason;
        PerformedBy = performedBy;
    }
}
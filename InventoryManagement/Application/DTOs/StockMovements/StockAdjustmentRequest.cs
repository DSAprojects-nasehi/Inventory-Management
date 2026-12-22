using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.DTOs.StockMovements;

public sealed class StockAdjustmentRequest
{
    public Guid ProductId { get; }
    public decimal Quantity { get; }
    public AdjustmentDirection Direction { get; }
    public string Reason { get; }
    public Guid PerformedBy { get; }

    public StockAdjustmentRequest(
        Guid productId,
        decimal quantity,
        AdjustmentDirection direction,
        string reason,
        Guid performedBy)
    {
        ProductId = productId;
        Quantity = quantity;
        Direction = direction;
        Reason = reason;
        PerformedBy = performedBy;
    }
}
namespace InventoryManagement.Application.DTOs.StockMovements;

public sealed class StockInRequest
{
    public Guid ProductId { get; }
    public decimal Quantity { get; }
    public Guid PerformedBy { get; }
    public string? Reason { get; }

    public StockInRequest(
        Guid productId,
        decimal quantity,
        Guid performedBy,
        string? reason = null)
    {
        ProductId = productId;
        Quantity = quantity;
        PerformedBy = performedBy;
        Reason = reason;
    }
}
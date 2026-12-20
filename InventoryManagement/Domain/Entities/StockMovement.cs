using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }

    public Guid ProductId { get; private set; }

    public StockMovementType MovementType { get; private set; }

    public decimal Quantity { get; private set; }

    public AdjustmentDirection? AdjustmentDirection { get; private set; }

    public Guid? ReversalOfMovementId { get; private set; }

    public string? Reason { get; private set; }

    public Guid PerformedBy { get; private set; }

    public DateTimeOffset RecordedAtUtc { get; private set; }

    private StockMovement()
    {
    }

    public static StockMovement CreateStockIn(
        Guid productId,
        decimal quantity,
        Guid performedBy,
        string? reason = null)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Validate Quantity
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Validate Performed By
        if (performedBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Performed By cannot be empty.",
                nameof(performedBy)
            );
        }

        // Normalize Optional Reason
        string? normalizedReason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        // Create Stock Movement
        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            MovementType = StockMovementType.StockIn,
            Quantity = quantity,
            AdjustmentDirection = null,
            ReversalOfMovementId = null,
            Reason = normalizedReason,
            PerformedBy = performedBy,
            RecordedAtUtc = DateTimeOffset.UtcNow
        };
    }
    
    
    public static StockMovement CreateStockOut(
        Guid productId,
        decimal quantity,
        Guid performedBy,
        string? reason = null)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Validate Quantity
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Validate Performed By
        if (performedBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Performed By cannot be empty.",
                nameof(performedBy)
            );
        }

        // Normalize Optional Reason
        string? normalizedReason = string.IsNullOrWhiteSpace(reason)
            ? null
            : reason.Trim();

        // Create Stock Movement
        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            MovementType = StockMovementType.StockOut,
            Quantity = quantity,
            AdjustmentDirection = null,
            ReversalOfMovementId = null,
            Reason = normalizedReason,
            PerformedBy = performedBy,
            RecordedAtUtc = DateTimeOffset.UtcNow
        };
    }
    
    
    public static StockMovement CreateAdjustment(
        Guid productId,
        decimal quantity,
        AdjustmentDirection direction,
        string reason,
        Guid performedBy)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Validate Quantity
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Validate Adjustment Direction
        if (!Enum.IsDefined(direction))
        {
            throw new ArgumentOutOfRangeException(
                nameof(direction),
                direction,
                "Invalid adjustment direction."
            );
        }

        // Validate Reason
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "Reason cannot be empty.",
                nameof(reason)
            );
        }

        // Validate Performed By
        if (performedBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Performed By cannot be empty.",
                nameof(performedBy)
            );
        }

        // Normalize Reason
        string normalizedReason = reason.Trim();

        // Create Stock Movement
        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            MovementType = StockMovementType.Adjustment,
            Quantity = quantity,
            AdjustmentDirection = direction,
            ReversalOfMovementId = null,
            Reason = normalizedReason,
            PerformedBy = performedBy,
            RecordedAtUtc = DateTimeOffset.UtcNow
        };
    }


    public static StockMovement CreateReversal(
        StockMovement originalMovement,
        string reason,
        Guid performedBy)
    {
        // Validate Original Movement
        if (originalMovement is null)
        {
            throw new ArgumentNullException(nameof(originalMovement));
        }

        // Prevent Reversing a Reversal
        if (originalMovement.MovementType == StockMovementType.Reversal)
        {
            throw new InvalidOperationException(
                "A reversal movement cannot be reversed."
            );
        }

        // Validate Reason
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "Reason cannot be empty.",
                nameof(reason)
            );
        }

        // Validate Performed By
        if (performedBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Performed By cannot be empty.",
                nameof(performedBy)
            );
        }

        // Normalize Reason
        string normalizedReason = reason.Trim();

        // Create Reversal Movement
        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = originalMovement.ProductId,
            MovementType = StockMovementType.Reversal,
            Quantity = originalMovement.Quantity,
            AdjustmentDirection = null,
            ReversalOfMovementId = originalMovement.Id,
            Reason = normalizedReason,
            PerformedBy = performedBy,
            RecordedAtUtc = DateTimeOffset.UtcNow
        };
    }
}
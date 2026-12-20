using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Tests;

public class StockMovementTests
{
    [Fact]
    public void CreateStockIn_WithValidData_ShouldCreateStockMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockIn(
            productId,
            100m,
            performedBy
        );

        // Assert
        Assert.NotEqual(Guid.Empty, movement.Id);
        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.StockIn, movement.MovementType);
        Assert.Equal(100m, movement.Quantity);
        Assert.Null(movement.AdjustmentDirection);
        Assert.Null(movement.ReversalOfMovementId);
        Assert.Null(movement.Reason);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal(TimeSpan.Zero, movement.RecordedAtUtc.Offset);
    }
    
    
    [Fact]
    public void CreateStockIn_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateStockIn(
                Guid.Empty,
                100m,
                performedBy
            )
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockIn_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateStockIn(
                    productId,
                    0m,
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    [Fact]
    public void CreateStockIn_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateStockIn(
                    productId,
                    -10m,
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockIn_WithEmptyPerformedBy_ShouldThrowArgumentException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateStockIn(
                productId,
                100m,
                Guid.Empty
            )
        );

        // Assert
        Assert.Equal("performedBy", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockIn_WithReasonContainingWhitespace_ShouldTrimReason()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockIn(
            productId,
            100m,
            performedBy,
            "  Initial stock receipt  "
        );

        // Assert
        Assert.Equal("Initial stock receipt", movement.Reason);
    }
    
    
    
    [Fact]
    public void CreateStockIn_WithWhitespaceReason_ShouldSetReasonToNull()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockIn(
            productId,
            100m,
            performedBy,
            "   "
        );

        // Assert
        Assert.Null(movement.Reason);
    }
    
    [Fact]
    public void CreateStockOut_WithValidData_ShouldCreateStockMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockOut(
            productId,
            30m,
            performedBy
        );

        // Assert
        Assert.NotEqual(Guid.Empty, movement.Id);
        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.StockOut, movement.MovementType);
        Assert.Equal(30m, movement.Quantity);
        Assert.Null(movement.AdjustmentDirection);
        Assert.Null(movement.ReversalOfMovementId);
        Assert.Null(movement.Reason);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal(TimeSpan.Zero, movement.RecordedAtUtc.Offset);
    }
    
    [Fact]
    public void CreateStockOut_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateStockOut(
                Guid.Empty,
                100m,
                performedBy
            )
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
    
    
    
    [Fact]
    public void CreateStockOut_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateStockOut(
                    productId,
                    0m,
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockOut_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateStockOut(
                    productId,
                    -10m,
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockOut_WithEmptyPerformedBy_ShouldThrowArgumentException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateStockOut(
                productId,
                100m,
                Guid.Empty
            )
        );

        // Assert
        Assert.Equal("performedBy", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateStockOut_WithReasonContainingWhitespace_ShouldTrimReason()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockOut(
            productId,
            100m,
            performedBy,
            "  Customer order  "
        );

        // Assert
        Assert.Equal("Customer order", movement.Reason);
    }
    
    [Fact]
    public void CreateStockOut_WithWhitespaceReason_ShouldSetReasonToNull()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateStockOut(
            productId,
            100m,
            performedBy,
            "   "
        );

        // Assert
        Assert.Null(movement.Reason);
    }
    
    [Fact]
    public void CreateAdjustment_WithValidData_ShouldCreateStockMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateAdjustment(
            productId,
            5m,
            AdjustmentDirection.Decrease,
            "Physical inventory discrepancy",
            performedBy
        );

        // Assert
        Assert.NotEqual(Guid.Empty, movement.Id);
        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.Adjustment, movement.MovementType);
        Assert.Equal(5m, movement.Quantity);
        Assert.Equal(
            AdjustmentDirection.Decrease,
            movement.AdjustmentDirection
        );
        Assert.Null(movement.ReversalOfMovementId);
        Assert.Equal("Physical inventory discrepancy", movement.Reason);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal(TimeSpan.Zero, movement.RecordedAtUtc.Offset);
    }
    
    [Fact]
    public void CreateAdjustment_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateAdjustment(
                Guid.Empty,
                5m,
                AdjustmentDirection.Decrease,
                "Physical inventory discrepancy",
                performedBy
            )
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateAdjustment_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateAdjustment(
                    productId,
                    0m,
                    AdjustmentDirection.Increase,
                    "Inventory correction",
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateAdjustment_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateAdjustment(
                    productId,
                    -5m,
                    AdjustmentDirection.Increase,
                    "Inventory correction",
                    performedBy
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateAdjustment_WithInvalidDirection_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        AdjustmentDirection invalidDirection =
            (AdjustmentDirection)999;

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => StockMovement.CreateAdjustment(
                    productId,
                    5m,
                    invalidDirection,
                    "Inventory correction",
                    performedBy
                )
            );

        // Assert
        Assert.Equal("direction", exception.ParamName);
    }
    
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAdjustment_WithInvalidReason_ShouldThrowArgumentException(
        string? reason)
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateAdjustment(
                productId,
                5m,
                AdjustmentDirection.Decrease,
                reason!,
                performedBy
            )
        );

        // Assert
        Assert.Equal("reason", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateAdjustment_WithEmptyPerformedBy_ShouldThrowArgumentException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateAdjustment(
                productId,
                5m,
                AdjustmentDirection.Decrease,
                "Inventory correction",
                Guid.Empty
            )
        );

        // Assert
        Assert.Equal("performedBy", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateAdjustment_WithReasonContainingWhitespace_ShouldTrimReason()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid performedBy = Guid.NewGuid();

        // Act
        StockMovement movement = StockMovement.CreateAdjustment(
            productId,
            5m,
            AdjustmentDirection.Decrease,
            "  Physical inventory discrepancy  ",
            performedBy
        );

        // Assert
        Assert.Equal("Physical inventory discrepancy", movement.Reason);
    }
    
    
    [Fact]
    public void CreateReversal_WithValidStockInMovement_ShouldCreateReversalMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid originalPerformedBy = Guid.NewGuid();
        Guid reversalPerformedBy = Guid.NewGuid();

        StockMovement originalMovement = StockMovement.CreateStockIn(
            productId,
            100m,
            originalPerformedBy
        );

        // Act
        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect stock-in quantity",
            reversalPerformedBy
        );

        // Assert
        Assert.NotEqual(Guid.Empty, reversal.Id);
        Assert.NotEqual(originalMovement.Id, reversal.Id);

        Assert.Equal(productId, reversal.ProductId);

        Assert.Equal(
            StockMovementType.Reversal,
            reversal.MovementType
        );

        Assert.Equal(
            originalMovement.Quantity,
            reversal.Quantity
        );

        Assert.Null(reversal.AdjustmentDirection);

        Assert.Equal(
            originalMovement.Id,
            reversal.ReversalOfMovementId
        );

        Assert.Equal(
            "Incorrect stock-in quantity",
            reversal.Reason
        );

        Assert.Equal(
            reversalPerformedBy,
            reversal.PerformedBy
        );

        Assert.Equal(
            TimeSpan.Zero,
            reversal.RecordedAtUtc.Offset
        );

        Assert.True(
            reversal.RecordedAtUtc >= originalMovement.RecordedAtUtc
        );
    }
    
    
    [Fact]
    public void CreateReversal_WithNullOriginalMovement_ShouldThrowArgumentNullException()
    {
        // Arrange
        Guid performedBy = Guid.NewGuid();

        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => StockMovement.CreateReversal(
                    null!,
                    "Incorrect stock movement",
                    performedBy
                )
            );

        // Assert
        Assert.Equal("originalMovement", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateReversal_WithReversalMovement_ShouldThrowInvalidOperationException()
    {
        // Arrange
        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect stock-in",
            Guid.NewGuid()
        );

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => StockMovement.CreateReversal(
                reversal,
                "Trying to reverse a reversal",
                Guid.NewGuid()
            )
        );
    }
    
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateReversal_WithInvalidReason_ShouldThrowArgumentException(
        string? reason)
    {
        // Arrange
        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateReversal(
                originalMovement,
                reason!,
                Guid.NewGuid()
            )
        );

        // Assert
        Assert.Equal("reason", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateReversal_WithEmptyPerformedBy_ShouldThrowArgumentException()
    {
        // Arrange
        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => StockMovement.CreateReversal(
                originalMovement,
                "Incorrect stock-in",
                Guid.Empty
            )
        );

        // Assert
        Assert.Equal("performedBy", exception.ParamName);
    }
    
    
    [Fact]
    public void CreateReversal_WithReasonContainingWhitespace_ShouldTrimReason()
    {
        // Arrange
        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        // Act
        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "  Incorrect stock-in quantity  ",
            Guid.NewGuid()
        );

        // Assert
        Assert.Equal(
            "Incorrect stock-in quantity",
            reversal.Reason
        );
    }
    
    [Fact]
    public void CreateReversal_WithStockOutMovement_ShouldCreateReversalMovement()
    {
        // Arrange
        StockMovement originalMovement = StockMovement.CreateStockOut(
            Guid.NewGuid(),
            30m,
            Guid.NewGuid()
        );

        // Act
        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect stock-out",
            Guid.NewGuid()
        );

        // Assert
        Assert.Equal(
            originalMovement.ProductId,
            reversal.ProductId
        );

        Assert.Equal(
            originalMovement.Quantity,
            reversal.Quantity
        );

        Assert.Equal(
            originalMovement.Id,
            reversal.ReversalOfMovementId
        );

        Assert.Equal(
            StockMovementType.Reversal,
            reversal.MovementType
        );

        Assert.Null(reversal.AdjustmentDirection);
    }
    
    
    
    [Fact]
    public void CreateReversal_WithAdjustmentIncreaseMovement_ShouldCreateReversalMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        StockMovement originalMovement = StockMovement.CreateAdjustment(
            productId,
            10m,
            AdjustmentDirection.Increase,
            "Incorrect inventory increase",
            Guid.NewGuid()
        );

        // Act
        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect adjustment direction",
            Guid.NewGuid()
        );

        // Assert
        Assert.Equal(productId, reversal.ProductId);

        Assert.Equal(
            StockMovementType.Reversal,
            reversal.MovementType
        );

        Assert.Equal(10m, reversal.Quantity);

        Assert.Equal(
            originalMovement.Id,
            reversal.ReversalOfMovementId
        );

        Assert.Null(reversal.AdjustmentDirection);
    }
    
    
    
    [Fact]
    public void CreateReversal_WithAdjustmentDecreaseMovement_ShouldCreateReversalMovement()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        StockMovement originalMovement = StockMovement.CreateAdjustment(
            productId,
            10m,
            AdjustmentDirection.Decrease,
            "Incorrect inventory decrease",
            Guid.NewGuid()
        );

        // Act
        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect adjustment direction",
            Guid.NewGuid()
        );

        // Assert
        Assert.Equal(productId, reversal.ProductId);

        Assert.Equal(
            StockMovementType.Reversal,
            reversal.MovementType
        );

        Assert.Equal(10m, reversal.Quantity);

        Assert.Equal(
            originalMovement.Id,
            reversal.ReversalOfMovementId
        );

        Assert.Null(reversal.AdjustmentDirection);
    }
    
}
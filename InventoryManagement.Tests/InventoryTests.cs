using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Exceptions;
namespace InventoryManagement.Tests;

public class InventoryTests
{
    [Fact]
    public void Constructor_WithValidProductId_ShouldInitializeInventory()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        Inventory inventory = new Inventory(productId);

        // Assert
        Assert.Equal(productId, inventory.ProductId);
        Assert.Equal(0m, inventory.QuantityOnHand);
        Assert.Equal(0m, inventory.MinimumStockLevel);
        Assert.Equal(InventoryStatus.OutOfStock, inventory.Status);
    }
    
    
    [Fact]
    public void Constructor_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new Inventory(Guid.Empty)
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
    
    
    [Fact]
    public void IncreaseStock_WithPositiveQuantity_ShouldIncreaseStockAndReturnNewQuantity()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        // Act
        decimal result = inventory.IncreaseStock(12.5m);

        // Assert
        Assert.Equal(12.5m, result);
        Assert.Equal(12.5m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void IncreaseStock_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.IncreaseStock(0m)
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(0m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void IncreaseStock_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.IncreaseStock(-10m)
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(0m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void IncreaseStock_WhenQuantityOverflows_ShouldThrowOverflowException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        inventory.IncreaseStock(decimal.MaxValue);

        // Act
        Assert.Throws<OverflowException>(
            () => inventory.IncreaseStock(1m)
        );

        // Assert
        Assert.Equal(decimal.MaxValue, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void DecreaseStock_WithValidQuantity_ShouldDecreaseStockAndReturnNewQuantity()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(20m);

        // Act
        decimal result = inventory.DecreaseStock(7.5m);

        // Assert
        Assert.Equal(12.5m, result);
        Assert.Equal(12.5m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void DecreaseStock_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(20m);

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.DecreaseStock(0m)
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(20m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void DecreaseStock_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(20m);

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.DecreaseStock(-5m)
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(20m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void DecreaseStock_WithInsufficientQuantity_ShouldThrowInsufficientStockException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(10m);

        // Act
        Assert.Throws<InsufficientStockException>(
            () => inventory.DecreaseStock(11m)
        );

        // Assert
        Assert.Equal(10m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void DecreaseStock_WithExactAvailableQuantity_ShouldSetStockToZero()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(10m);

        // Act
        decimal result = inventory.DecreaseStock(10m);

        // Assert
        Assert.Equal(0m, result);
        Assert.Equal(0m, inventory.QuantityOnHand);
        Assert.Equal(InventoryStatus.OutOfStock, inventory.Status);
    }
    
    
    [Fact]
    public void AdjustStock_WithIncreaseDirection_ShouldIncreaseStockAndReturnNewQuantity()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(100m);

        // Act
        decimal result = inventory.AdjustStock(
            20m,
            AdjustmentDirection.Increase
        );

        // Assert
        Assert.Equal(120m, result);
        Assert.Equal(120m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void AdjustStock_WithDecreaseDirection_ShouldDecreaseStockAndReturnNewQuantity()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(100m);

        // Act
        decimal result = inventory.AdjustStock(
            20m,
            AdjustmentDirection.Decrease
        );

        // Assert
        Assert.Equal(80m, result);
        Assert.Equal(80m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void AdjustStock_WithZeroQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(100m);

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.AdjustStock(
                    0m,
                    AdjustmentDirection.Increase
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(100m, inventory.QuantityOnHand);
    }
    
    
    [Fact]
    public void AdjustStock_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(100m);

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.AdjustStock(
                    -10m,
                    AdjustmentDirection.Increase
                )
            );

        // Assert
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(100m, inventory.QuantityOnHand);
    }
    
    
    
    [Fact]
    public void AdjustStock_WithInsufficientStock_ShouldThrowInsufficientStockException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(10m);

        // Act
        Assert.Throws<InsufficientStockException>(
            () => inventory.AdjustStock(
                15m,
                AdjustmentDirection.Decrease
            )
        );

        // Assert
        Assert.Equal(10m, inventory.QuantityOnHand);
    }
    
    
    
    [Fact]
    public void AdjustStock_WithInvalidDirection_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(100m);

        AdjustmentDirection invalidDirection =
            (AdjustmentDirection)999;

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.AdjustStock(10m, invalidDirection)
            );

        // Assert
        Assert.Equal("direction", exception.ParamName);
        Assert.Equal(100m, inventory.QuantityOnHand);
    }
    
    
    
    [Fact]
    public void SetMinimumStockLevel_WithPositiveValue_ShouldUpdateMinimumStockLevel()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(12m);

        // Act
        inventory.SetMinimumStockLevel(20m);

        // Assert
        Assert.Equal(12m, inventory.QuantityOnHand);
        Assert.Equal(20m, inventory.MinimumStockLevel);
        Assert.Equal(InventoryStatus.LowStock, inventory.Status);
    }
    
    
    
    [Fact]
    public void SetMinimumStockLevel_WithZeroValue_ShouldAcceptZero()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(10m);

        // Act
        inventory.SetMinimumStockLevel(0m);

        // Assert
        Assert.Equal(10m, inventory.QuantityOnHand);
        Assert.Equal(0m, inventory.MinimumStockLevel);
        Assert.Equal(InventoryStatus.Normal, inventory.Status);
    }
    
    
    
    [Fact]
    public void SetMinimumStockLevel_WithNegativeValue_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(10m);
        inventory.SetMinimumStockLevel(5m);

        // Act
        ArgumentOutOfRangeException exception =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => inventory.SetMinimumStockLevel(-5m)
            );

        // Assert
        Assert.Equal("minimumStockLevel", exception.ParamName);
        Assert.Equal(5m, inventory.MinimumStockLevel);
        Assert.Equal(10m, inventory.QuantityOnHand);
    }
    
    [Fact]
    public void Status_WhenQuantityEqualsMinimumStockLevel_ShouldBeNormal()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        inventory.IncreaseStock(20m);
        inventory.SetMinimumStockLevel(20m);

        // Assert
        Assert.Equal(InventoryStatus.Normal, inventory.Status);
    }
    
    
    [Fact]
    public void Status_WhenQuantityIsZeroAndMinimumStockLevelIsPositive_ShouldBeOutOfStock()
    {
        // Arrange
        Inventory inventory = new Inventory(Guid.NewGuid());

        inventory.SetMinimumStockLevel(20m);

        // Assert
        Assert.Equal(InventoryStatus.OutOfStock, inventory.Status);
    }
}
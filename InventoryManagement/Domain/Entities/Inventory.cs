using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Exceptions;

namespace InventoryManagement.Domain.Entities;

public class Inventory
{
    public Guid ProductId { get; private set; }

    public decimal QuantityOnHand { get; private set; }

    public decimal MinimumStockLevel { get; private set; }

    public InventoryStatus Status =>
        QuantityOnHand == 0
            ? InventoryStatus.OutOfStock
            : QuantityOnHand < MinimumStockLevel
                ? InventoryStatus.LowStock
                : InventoryStatus.Normal;
    
    
    public Inventory(Guid productId)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Initialize Inventory
        ProductId = productId;
        QuantityOnHand = 0m;
        MinimumStockLevel = 0m;
    }
    
    
    public decimal IncreaseStock(decimal quantity)
    {
        // Validate Quantity
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Calculate New Quantity
        decimal newQuantity = QuantityOnHand + quantity;

        // Update Inventory
        QuantityOnHand = newQuantity;

        // Return New Quantity
        return newQuantity;
    }
    
    
    public decimal DecreaseStock(decimal quantity)
    {
        // Validate Quantity
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Check Available Stock
        if (quantity > QuantityOnHand)
        {
            throw new InsufficientStockException();
        }

        // Calculate New Quantity
        decimal newQuantity = QuantityOnHand - quantity;

        // Update Inventory
        QuantityOnHand = newQuantity;

        // Return New Quantity
        return newQuantity;
    }
    
    
    
    public decimal AdjustStock(
        decimal quantity,
        AdjustmentDirection direction)
    {
        return direction switch
        {
            AdjustmentDirection.Increase =>
                IncreaseStock(quantity),

            AdjustmentDirection.Decrease =>
                DecreaseStock(quantity),

            _ => throw new ArgumentOutOfRangeException(
                nameof(direction),
                direction,
                "Invalid adjustment direction."
            )
        };
    }
    
    
    
    public void SetMinimumStockLevel(decimal minimumStockLevel)
    {
        // Validate Minimum Stock Level
        if (minimumStockLevel < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumStockLevel),
                "Minimum stock level cannot be negative."
            );
        }

        // Update Minimum Stock Level
        MinimumStockLevel = minimumStockLevel;
    }
}
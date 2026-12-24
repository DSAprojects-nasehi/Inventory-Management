using InventoryManagement.Application.DTOs.Inventories;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Services;

public class InventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        ArgumentNullException.ThrowIfNull(inventoryRepository);

        _inventoryRepository = inventoryRepository;
    }

    public void SetMinimumStockLevel(
        Guid productId,
        decimal minimumStockLevel)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));
        }

        var inventory = _inventoryRepository.GetByProductId(productId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(productId);
        }

        inventory.SetMinimumStockLevel(minimumStockLevel);

        _inventoryRepository.Update(inventory);
    }


    public InventoryDetailsResult GetInventoryByProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId));
        }

        var inventory = _inventoryRepository.GetByProductId(productId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(productId);
        }

        return new InventoryDetailsResult(
            inventory.ProductId,
            inventory.QuantityOnHand,
            inventory.MinimumStockLevel,
            inventory.Status);
    }


    public IReadOnlyList<InventoryDetailsResult> GetAllInventories()
    {
        return _inventoryRepository.GetAll()
            .Select(MapToInventoryDetailsResult)
            .ToList();
    }

    public IReadOnlyList<InventoryDetailsResult> GetLowStockInventories()
    {
        return _inventoryRepository.GetAll()
            .Where(inventory => inventory.Status == InventoryStatus.LowStock)
            .Select(MapToInventoryDetailsResult)
            .ToList();
    }

    private static InventoryDetailsResult MapToInventoryDetailsResult(
        Inventory inventory)
    {
        return new InventoryDetailsResult(
            inventory.ProductId,
            inventory.QuantityOnHand,
            inventory.MinimumStockLevel,
            inventory.Status);
    }
}
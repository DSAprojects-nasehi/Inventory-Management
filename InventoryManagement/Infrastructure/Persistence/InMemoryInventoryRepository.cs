using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.Persistence;

public class InMemoryInventoryRepository : IInventoryRepository
{
    private readonly Dictionary<Guid, Inventory> _inventories = new();

    public Inventory? GetByProductId(Guid productId)
    {
        // Find Inventory
        if (!_inventories.TryGetValue(productId, out Inventory? inventory))
        {
            return null;
        }

        return inventory;
    }

    public void Add(Inventory inventory)
    {
        // Validate Inventory
        if (inventory is null)
        {
            throw new ArgumentNullException(nameof(inventory));
        }

        // Add Inventory
        bool added = _inventories.TryAdd(
            inventory.ProductId,
            inventory
        );

        if (!added)
        {
            throw new InvalidOperationException(
                $"Inventory for product '{inventory.ProductId}' already exists."
            );
        }
    }

    public void Update(Inventory inventory)
    {
        // Validate Inventory
        if (inventory is null)
        {
            throw new ArgumentNullException(nameof(inventory));
        }

        // Check Inventory Existence
        if (!_inventories.ContainsKey(inventory.ProductId))
        {
            throw new KeyNotFoundException(
                $"Inventory for product '{inventory.ProductId}' was not found."
            );
        }

        // Replace Inventory
        _inventories[inventory.ProductId] = inventory;
    }

    public IReadOnlyList<Inventory> GetAll()
    {
        return _inventories.Values.ToList();
    }
}
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface IInventoryRepository
{
    Inventory? GetByProductId(Guid productId);

    void Add(Inventory inventory);

    void Update(Inventory inventory);

    IReadOnlyList<Inventory> GetAll();
}
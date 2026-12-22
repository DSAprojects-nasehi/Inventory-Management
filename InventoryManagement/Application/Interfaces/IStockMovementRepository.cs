using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface IStockMovementRepository
{
    void Add(StockMovement movement);

    StockMovement? GetById(Guid movementId);

    bool ExistsReversalFor(Guid originalMovementId);

    IReadOnlyList<StockMovement> GetByProductId(Guid productId);
}
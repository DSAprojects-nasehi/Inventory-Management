using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Infrastructure.Persistence;

public class InMemoryStockMovementRepository : IStockMovementRepository
{
    private readonly Dictionary<Guid, StockMovement> _movements = new();

    public void Add(StockMovement movement)
    {
        // Validate Movement
        if (movement is null)
        {
            throw new ArgumentNullException(nameof(movement));
        }

        // Add Movement
        bool added = _movements.TryAdd(
            movement.Id,
            movement
        );

        if (!added)
        {
            throw new InvalidOperationException(
                $"Stock movement '{movement.Id}' already exists."
            );
        }
    }

    public StockMovement? GetById(Guid movementId)
    {
        // Find Movement
        if (!_movements.TryGetValue(
                movementId,
                out StockMovement? movement))
        {
            return null;
        }

        return movement;
    }

    public bool ExistsReversalFor(Guid originalMovementId)
    {
        return _movements.Values.Any(
            movement =>
                movement.MovementType == StockMovementType.Reversal &&
                movement.ReversalOfMovementId == originalMovementId
        );
    }

    public IReadOnlyList<StockMovement> GetByProductId(Guid productId)
    {
        return _movements.Values
            .Where(movement => movement.ProductId == productId)
            .ToList();
    }
}
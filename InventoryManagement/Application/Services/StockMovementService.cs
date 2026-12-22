using InventoryManagement.Application.DTOs.StockMovements;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Services;

public class StockMovementService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IStockMovementRepository _stockMovementRepository;

    public StockMovementService(
        IInventoryRepository inventoryRepository,
        IStockMovementRepository stockMovementRepository)
    {
        ArgumentNullException.ThrowIfNull(inventoryRepository);
        ArgumentNullException.ThrowIfNull(stockMovementRepository);

        _inventoryRepository = inventoryRepository;
        _stockMovementRepository = stockMovementRepository;
    }

    public void StockIn(StockInRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var stockMovement = StockMovement.CreateStockIn(
            request.ProductId,
            request.Quantity,
            request.PerformedBy,
            request.Reason);

        var inventory = _inventoryRepository.GetByProductId(request.ProductId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(request.ProductId);
        }

        inventory.IncreaseStock(request.Quantity);

        _inventoryRepository.Update(inventory);

        _stockMovementRepository.Add(stockMovement);
    }


    public void StockOut(StockOutRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var stockMovement = StockMovement.CreateStockOut(
            request.ProductId,
            request.Quantity,
            request.PerformedBy,
            request.Reason);

        var inventory = _inventoryRepository.GetByProductId(request.ProductId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(request.ProductId);
        }

        inventory.DecreaseStock(request.Quantity);

        _inventoryRepository.Update(inventory);

        _stockMovementRepository.Add(stockMovement);
    }



    public void Adjust(StockAdjustmentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var stockMovement = StockMovement.CreateAdjustment(
            request.ProductId,
            request.Quantity,
            request.Direction,
            request.Reason,
            request.PerformedBy);

        var inventory = _inventoryRepository.GetByProductId(request.ProductId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(request.ProductId);
        }

        inventory.AdjustStock(
            request.Quantity,
            request.Direction);

        _inventoryRepository.Update(inventory);

        _stockMovementRepository.Add(stockMovement);
    }


    public void Reverse(StockReversalRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var originalMovement = _stockMovementRepository.GetById(
            request.OriginalMovementId);

        if (originalMovement is null)
        {
            throw new StockMovementNotFoundException(
                request.OriginalMovementId);
        }

        if (_stockMovementRepository.ExistsReversalFor(originalMovement.Id))
        {
            throw new StockMovementAlreadyReversedException(
                originalMovement.Id);
        }

        var inventory = _inventoryRepository.GetByProductId(
            originalMovement.ProductId);

        if (inventory is null)
        {
            throw new InventoryNotFoundException(originalMovement.ProductId);
        }

        var reversalMovement = StockMovement.CreateReversal(
            originalMovement,
            request.Reason,
            request.PerformedBy);

        switch (originalMovement.MovementType)
        {
            case StockMovementType.StockIn:
                inventory.DecreaseStock(originalMovement.Quantity);
                break;

            case StockMovementType.StockOut:
                inventory.IncreaseStock(originalMovement.Quantity);
                break;

            case StockMovementType.Adjustment:
                var reversalDirection = originalMovement.AdjustmentDirection switch
                {
                    AdjustmentDirection.Increase => AdjustmentDirection.Decrease,
                    AdjustmentDirection.Decrease => AdjustmentDirection.Increase,
                    _ => throw new InvalidOperationException(
                        "The original adjustment has an invalid direction.")
                };

                inventory.AdjustStock(
                    originalMovement.Quantity,
                    reversalDirection);
                break;

            default:
                throw new InvalidOperationException(
                    "A reversal movement cannot be reversed.");
        }

        _inventoryRepository.Update(inventory);

        _stockMovementRepository.Add(reversalMovement);
    }
}
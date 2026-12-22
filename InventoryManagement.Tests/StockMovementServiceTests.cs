using InventoryManagement.Application.DTOs.StockMovements;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Exceptions;
using InventoryManagement.Infrastructure.Persistence;
using Xunit;

public class StockMovementServiceTests
{
    [Fact]
    public void StockIn_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var productId = Guid.NewGuid();

        var request = new StockInRequest(
            productId,
            10m,
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.StockIn(request));

        // Assert
        Assert.Equal(productId, exception.ProductId);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockIn_WhenInventoryExists_IncreasesQuantityAndRecordsStockMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            10m,
            performedBy,
            "Purchase from supplier");

        // Act
        service.StockIn(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(10m, updatedInventory.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        var movement = Assert.Single(movements);

        Assert.Equal(StockMovementType.StockIn, movement.MovementType);
        Assert.Equal(10m, movement.Quantity);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal("Purchase from supplier", movement.Reason);
        Assert.Equal(productId, movement.ProductId);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void StockIn_WhenQuantityIsNotPositive_ThrowsArgumentOutOfRangeException(
        decimal quantity)
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            quantity,
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.StockIn(request));

        // Assert
        Assert.Equal("quantity", exception.ParamName);

        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(0m, updatedInventory.QuantityOnHand);

        Assert.Empty(stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockIn_WhenPerformedByIsEmpty_ThrowsArgumentExceptionWithoutChangingInventory()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            10m,
            Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => service.StockIn(request));

        // Assert
        Assert.Equal("performedBy", exception.ParamName);

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        Assert.Empty(stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockIn_WhenQuantityIsFractional_PreservesFractionalQuantity()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            2.75m,
            Guid.NewGuid());

        // Act
        service.StockIn(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(2.75m, updatedInventory.QuantityOnHand);

        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal(2.75m, movement.Quantity);
    }


    [Fact]
    public void StockIn_WhenExecutedMultipleTimes_AccumulatesQuantityAndRecordsEachMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var firstRequest = new StockInRequest(
            productId,
            10m,
            performedBy);

        var secondRequest = new StockInRequest(
            productId,
            2.75m,
            performedBy);

        // Act
        service.StockIn(firstRequest);
        service.StockIn(secondRequest);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(12.75m, updatedInventory.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);
        Assert.Equal(12.75m, movements.Sum(movement => movement.Quantity));
    }

    [Fact]
    public void StockIn_WhenQuantityIncreaseCausesOverflow_DoesNotChangeInventoryOrRecordMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(decimal.MaxValue);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            1m,
            Guid.NewGuid());

        // Act
        Assert.Throws<OverflowException>(
            () => service.StockIn(request));

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(decimal.MaxValue, updatedInventory.QuantityOnHand);

        Assert.Empty(stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void Constructor_WhenInventoryRepositoryIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var stockMovementRepository = new InMemoryStockMovementRepository();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => new StockMovementService(
                null!,
                stockMovementRepository));

        // Assert
        Assert.Equal("inventoryRepository", exception.ParamName);
    }


    [Fact]
    public void Constructor_WhenStockMovementRepositoryIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => new StockMovementService(
                inventoryRepository,
                null!));

        // Assert
        Assert.Equal("stockMovementRepository", exception.ParamName);
    }


    [Fact]
    public void StockIn_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.StockIn(null!));

        // Assert
        Assert.Equal("request", exception.ParamName);

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        Assert.Empty(stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockIn_WhenReasonContainsSurroundingWhitespace_TrimsReason()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            10m,
            Guid.NewGuid(),
            "  Purchase from supplier  ");

        // Act
        service.StockIn(request);

        // Assert
        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal("Purchase from supplier", movement.Reason);
    }



    [Fact]
    public void StockIn_WhenReasonIsNotProvided_RecordsMovementWithNullReason()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            10m,
            Guid.NewGuid());

        // Act
        service.StockIn(request);

        // Assert
        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Null(movement.Reason);
    }



    [Fact]
    public void StockIn_WhenAnotherProductExists_DoesNotChangeOtherProductInventory()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var firstProductId = Guid.NewGuid();
        var secondProductId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(firstProductId));
        inventoryRepository.Add(new Inventory(secondProductId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            firstProductId,
            10m,
            Guid.NewGuid());

        // Act
        service.StockIn(request);

        // Assert
        Assert.Equal(
            10m,
            inventoryRepository.GetByProductId(firstProductId)!.QuantityOnHand);

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(secondProductId)!.QuantityOnHand);

        Assert.Single(stockMovementRepository.GetByProductId(firstProductId));

        Assert.Empty(stockMovementRepository.GetByProductId(secondProductId));
    }



    [Fact]
    public void StockIn_WhenMinimumStockLevelIsConfigured_PreservesMinimumStockLevel()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.SetMinimumStockLevel(15m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            productId,
            10m,
            Guid.NewGuid());

        // Act
        service.StockIn(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId)!;

        Assert.Equal(10m, updatedInventory.QuantityOnHand);
        Assert.Equal(15m, updatedInventory.MinimumStockLevel);
        Assert.Equal(InventoryStatus.LowStock, updatedInventory.Status);
    }

    [Fact]
    public void StockIn_WhenProductIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockInRequest(
            Guid.Empty,
            10m,
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => service.StockIn(request));

        // Assert
        Assert.Equal("productId", exception.ParamName);

    }



    [Fact]
    public void StockOut_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var productId = Guid.NewGuid();

        var request = new StockOutRequest(
            productId,
            10m,
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.StockOut(request));

        // Assert
        Assert.Equal(productId, exception.ProductId);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockOut_WhenQuantityExceedsAvailableStock_ThrowsInsufficientStockExceptionWithoutChangingInventory()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(5m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockOutRequest(
            productId,
            10m,
            Guid.NewGuid());

        // Act
        Assert.Throws<InsufficientStockException>(
            () => service.StockOut(request));

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(5m, updatedInventory.QuantityOnHand);

        Assert.Empty(stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void StockOut_WhenInventoryExists_DecreasesQuantityAndRecordsStockMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(20m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockOutRequest(
            productId,
            7.5m,
            performedBy,
            "Customer order");

        // Act
        service.StockOut(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(12.5m, updatedInventory.QuantityOnHand);

        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.StockOut, movement.MovementType);
        Assert.Equal(7.5m, movement.Quantity);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal("Customer order", movement.Reason);
    }




    [Fact]
    public void StockOut_WhenExecutedMultipleTimes_AccumulatesQuantityAndRecordsEachMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(20m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var firstRequest = new StockOutRequest(
            productId,
            5m,
            performedBy);

        var secondRequest = new StockOutRequest(
            productId,
            3m,
            performedBy);

        // Act
        service.StockOut(firstRequest);
        service.StockOut(secondRequest);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(12m, updatedInventory.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);
        Assert.All(
            movements,
            movement => Assert.Equal(
                StockMovementType.StockOut,
                movement.MovementType));

        Assert.Contains(movements, movement => movement.Quantity == 5m);
        Assert.Contains(movements, movement => movement.Quantity == 3m);

        Assert.Equal(8m, movements.Sum(movement => movement.Quantity));

        Assert.Equal(8m, movements.Sum(movement => movement.Quantity));
        Assert.All(
            movements,
            movement => Assert.Equal(
                StockMovementType.StockOut,
                movement.MovementType));
    }



    [Fact]
    public void StockOut_WhenAnotherProductExists_DoesNotChangeOtherProductInventory()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var firstProductId = Guid.NewGuid();
        var secondProductId = Guid.NewGuid();

        var firstInventory = new Inventory(firstProductId);
        firstInventory.IncreaseStock(10m);

        var secondInventory = new Inventory(secondProductId);
        secondInventory.IncreaseStock(7m);

        inventoryRepository.Add(firstInventory);
        inventoryRepository.Add(secondInventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockOutRequest(
            firstProductId,
            4m,
            Guid.NewGuid());

        // Act
        service.StockOut(request);

        // Assert
        Assert.Equal(
            6m,
            inventoryRepository.GetByProductId(firstProductId)!.QuantityOnHand);

        Assert.Equal(
            7m,
            inventoryRepository.GetByProductId(secondProductId)!.QuantityOnHand);

        Assert.Single(
            stockMovementRepository.GetByProductId(firstProductId));

        Assert.Empty(
            stockMovementRepository.GetByProductId(secondProductId));
    }



    [Fact]
    public void StockOut_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.StockOut(null!));

        // Assert
        Assert.Equal("request", exception.ParamName);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);
    }


    [Fact]
    public void Adjust_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var productId = Guid.NewGuid();

        var request = new StockAdjustmentRequest(
            productId,
            5m,
            AdjustmentDirection.Increase,
            "Physical inventory count correction",
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.Adjust(request));

        // Assert
        Assert.Equal(productId, exception.ProductId);

        Assert.Null(inventoryRepository.GetByProductId(productId));

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void Adjust_WhenDirectionIsIncrease_IncreasesQuantityAndRecordsAdjustment()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(10m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockAdjustmentRequest(
            productId,
            5m,
            AdjustmentDirection.Increase,
            "Physical inventory correction",
            performedBy);

        // Act
        service.Adjust(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(15m, updatedInventory.QuantityOnHand);

        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.Adjustment, movement.MovementType);
        Assert.Equal(5m, movement.Quantity);
        Assert.Equal(AdjustmentDirection.Increase, movement.AdjustmentDirection);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal("Physical inventory correction", movement.Reason);
    }



    [Fact]
    public void Adjust_WhenDirectionIsDecrease_DecreasesQuantityAndRecordsAdjustment()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(20m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockAdjustmentRequest(
            productId,
            5m,
            AdjustmentDirection.Decrease,
            "Damaged goods correction",
            performedBy);

        // Act
        service.Adjust(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(15m, updatedInventory.QuantityOnHand);

        var movement = Assert.Single(
            stockMovementRepository.GetByProductId(productId));

        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(StockMovementType.Adjustment, movement.MovementType);
        Assert.Equal(5m, movement.Quantity);
        Assert.Equal(AdjustmentDirection.Decrease, movement.AdjustmentDirection);
        Assert.Equal(performedBy, movement.PerformedBy);
        Assert.Equal("Damaged goods correction", movement.Reason);
    }



    [Fact]
    public void Adjust_WhenDecreaseExceedsAvailableStock_ThrowsInsufficientStockExceptionWithoutRecordingMovement()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(5m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockAdjustmentRequest(
            productId,
            10m,
            AdjustmentDirection.Decrease,
            "Physical inventory correction",
            Guid.NewGuid());

        // Act
        Assert.Throws<InsufficientStockException>(
            () => service.Adjust(request));

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(5m, updatedInventory.QuantityOnHand);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }

    [Fact]
    public void Adjust_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.Adjust(null!));

        // Assert
        Assert.Equal("request", exception.ParamName);

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }


    [Fact]
    public void Reverse_WhenOriginalMovementDoesNotExist_ThrowsStockMovementNotFoundException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var originalMovementId = Guid.NewGuid();

        var request = new StockReversalRequest(
            originalMovementId,
            "Incorrect stock movement",
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<StockMovementNotFoundException>(
            () => service.Reverse(request));

        // Assert
        Assert.Equal(originalMovementId, exception.MovementId);

        Assert.Null(stockMovementRepository.GetById(originalMovementId));
    }



    [Fact]
    public void Reverse_WhenOriginalMovementIsAlreadyReversed_ThrowsStockMovementAlreadyReversedExceptionWithoutChangingInventory()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateStockOut(
            productId,
            10m,
            performedBy);

        var existingReversal = StockMovement.CreateReversal(
            originalMovement,
            "Original reversal",
            performedBy);

        stockMovementRepository.Add(originalMovement);
        stockMovementRepository.Add(existingReversal);

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(10m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Duplicate reversal attempt",
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<StockMovementAlreadyReversedException>(
            () => service.Reverse(request));

        // Assert
        Assert.Equal(originalMovement.Id, exception.OriginalMovementId);

        Assert.Equal(
            10m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        Assert.Equal(
            2,
            stockMovementRepository.GetByProductId(productId).Count);
    }


    [Fact]
    public void Reverse_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundExceptionWithoutRecordingReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateStockOut(
            productId,
            10m,
            performedBy);

        stockMovementRepository.Add(originalMovement);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Reverse incorrect stock movement",
            Guid.NewGuid());

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.Reverse(request));

        // Assert
        Assert.Equal(productId, exception.ProductId);

        Assert.Null(inventoryRepository.GetByProductId(productId));

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Single(movements);
        Assert.Equal(originalMovement.Id, movements[0].Id);
        Assert.Equal(
            StockMovementType.StockOut,
            movements[0].MovementType);
    }



    [Fact]
    public void Reverse_WhenOriginalMovementIsStockIn_ReversesStockAndRecordsReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var originalPerformer = Guid.NewGuid();
        var reversalPerformer = Guid.NewGuid();

        var originalMovement = StockMovement.CreateStockIn(
            productId,
            10m,
            originalPerformer);

        stockMovementRepository.Add(originalMovement);

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(10m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Incorrect stock entry",
            reversalPerformer);

        // Act
        service.Reverse(request);

        // Assert
        var updatedInventory = inventoryRepository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(0m, updatedInventory.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);

        var reversal = Assert.Single(movements, movement =>
                movement.MovementType == StockMovementType.Reversal);

        Assert.Equal(productId, reversal.ProductId);
        Assert.Equal(10m, reversal.Quantity);
        Assert.Equal(originalMovement.Id, reversal.ReversalOfMovementId);
        Assert.Equal(reversalPerformer, reversal.PerformedBy);
        Assert.Equal("Incorrect stock entry", reversal.Reason);

        Assert.Contains(
            movements,
            movement => movement.Id == originalMovement.Id);
    }



    [Fact]
    public void Reverse_WhenOriginalMovementIsStockOut_IncreasesStockAndRecordsReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateStockOut(
            productId,
            10m,
            performedBy);

        stockMovementRepository.Add(originalMovement);

        var inventory = new Inventory(productId);
        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Incorrect stock removal",
            Guid.NewGuid());

        // Act
        service.Reverse(request);

        // Assert
        Assert.Equal(
            10m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);

        var reversal = Assert.Single(
            movements,
            movement => movement.MovementType == StockMovementType.Reversal);

        Assert.Equal(originalMovement.Id, reversal.ReversalOfMovementId);
        Assert.Equal(10m, reversal.Quantity);
    }


    [Fact]
    public void Reverse_WhenOriginalAdjustmentIsIncrease_DecreasesStockAndRecordsReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateAdjustment(
            productId,
            10m,
            AdjustmentDirection.Increase,
            "Physical inventory correction",
            performedBy);

        stockMovementRepository.Add(originalMovement);

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(10m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Incorrect adjustment",
            Guid.NewGuid());

        // Act
        service.Reverse(request);

        // Assert
        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);

        var reversal = Assert.Single(
            movements,
            movement => movement.MovementType == StockMovementType.Reversal);

        Assert.Equal(originalMovement.Id, reversal.ReversalOfMovementId);
        Assert.Equal(10m, reversal.Quantity);
    }


    [Fact]
    public void Reverse_WhenOriginalAdjustmentIsDecrease_IncreasesStockAndRecordsReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateAdjustment(
            productId,
            10m,
            AdjustmentDirection.Decrease,
            "Physical inventory correction",
            performedBy);

        stockMovementRepository.Add(originalMovement);

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(15m);
        inventory.DecreaseStock(10m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Incorrect adjustment",
            Guid.NewGuid());

        // Act
        service.Reverse(request);

        // Assert
        Assert.Equal(
            15m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);

        var reversal = Assert.Single(
            movements,
            movement => movement.MovementType == StockMovementType.Reversal);

        Assert.Equal(originalMovement.Id, reversal.ReversalOfMovementId);
        Assert.Equal(10m, reversal.Quantity);
    }



    [Fact]
    public void Reverse_WhenStockInCannotBeFullyReversed_ThrowsInsufficientStockExceptionWithoutRecordingReversal()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();
        var performedBy = Guid.NewGuid();

        var originalMovement = StockMovement.CreateStockIn(
            productId,
            10m,
            performedBy);

        var subsequentMovement = StockMovement.CreateStockOut(
            productId,
            4m,
            performedBy);

        stockMovementRepository.Add(originalMovement);
        stockMovementRepository.Add(subsequentMovement);

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(10m);
        inventory.DecreaseStock(4m);

        inventoryRepository.Add(inventory);

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        var request = new StockReversalRequest(
            originalMovement.Id,
            "Reverse original stock entry",
            Guid.NewGuid());

        // Act
        Assert.Throws<InsufficientStockException>(
            () => service.Reverse(request));

        // Assert
        Assert.Equal(
            6m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        var movements = stockMovementRepository.GetByProductId(productId);

        Assert.Equal(2, movements.Count);

        Assert.DoesNotContain(
            movements,
            movement => movement.MovementType == StockMovementType.Reversal);
    }


    [Fact]
    public void Reverse_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var inventoryRepository = new InMemoryInventoryRepository();
        var stockMovementRepository = new InMemoryStockMovementRepository();

        var productId = Guid.NewGuid();

        inventoryRepository.Add(new Inventory(productId));

        var service = new StockMovementService(
            inventoryRepository,
            stockMovementRepository);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.Reverse(null!));

        // Assert
        Assert.Equal("request", exception.ParamName);

        Assert.Equal(
            0m,
            inventoryRepository.GetByProductId(productId)!.QuantityOnHand);

        Assert.Empty(
            stockMovementRepository.GetByProductId(productId));
    }

}
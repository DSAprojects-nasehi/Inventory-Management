using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
namespace InventoryManagement.Tests;

public class InventoryServiceTests
{
    [Fact]
    public void Constructor_WhenInventoryRepositoryIsNull_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new InventoryService(null!));

        Assert.Equal("inventoryRepository", exception.ParamName);
    }

    [Fact]
    public void SetMinimumStockLevel_WhenInventoryExists_UpdatesMinimumStockLevelWithoutChangingQuantity()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(5m);

        repository.Add(inventory);

        var service = new InventoryService(repository);

        // Act
        service.SetMinimumStockLevel(productId, 10m);

        // Assert
        var updatedInventory = repository.GetByProductId(productId);

        Assert.NotNull(updatedInventory);
        Assert.Equal(10m, updatedInventory.MinimumStockLevel);
        Assert.Equal(5m, updatedInventory.QuantityOnHand);
        Assert.Equal(InventoryStatus.LowStock, updatedInventory.Status);
    }


    [Fact]
    public void SetMinimumStockLevel_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundException()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        var productId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.SetMinimumStockLevel(productId, 10m));

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Null(repository.GetByProductId(productId));
    }

    [Fact]
    public void SetMinimumStockLevel_WhenProductIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => service.SetMinimumStockLevel(Guid.Empty, 10m));

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }


    [Fact]
    public void GetInventoryByProductId_WhenInventoryExists_ReturnsCorrectInventoryDetails()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();

        var productId = Guid.NewGuid();

        var inventory = new Inventory(productId);
        inventory.IncreaseStock(8m);
        inventory.SetMinimumStockLevel(10m);

        repository.Add(inventory);

        var service = new InventoryService(repository);

        // Act
        var result = service.GetInventoryByProductId(productId);

        // Assert
        Assert.Equal(productId, result.ProductId);
        Assert.Equal(8m, result.QuantityOnHand);
        Assert.Equal(10m, result.MinimumStockLevel);
        Assert.Equal(InventoryStatus.LowStock, result.Status);
    }


    [Fact]
    public void GetInventoryByProductId_WhenInventoryDoesNotExist_ThrowsInventoryNotFoundException()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        var productId = Guid.NewGuid();

        // Act
        var exception = Assert.Throws<InventoryNotFoundException>(
            () => service.GetInventoryByProductId(productId));

        // Assert
        Assert.Equal(productId, exception.ProductId);
    }


    [Fact]
    public void GetInventoryByProductId_WhenProductIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => service.GetInventoryByProductId(Guid.Empty));

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }



    [Fact]
    public void GetAllInventories_WhenInventoriesExist_ReturnsAllInventoryDetails()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();

        var firstProductId = Guid.NewGuid();
        var secondProductId = Guid.NewGuid();

        var firstInventory = new Inventory(firstProductId);
        firstInventory.IncreaseStock(10m);
        firstInventory.SetMinimumStockLevel(5m);

        var secondInventory = new Inventory(secondProductId);
        secondInventory.IncreaseStock(8m);
        secondInventory.SetMinimumStockLevel(12m);

        repository.Add(firstInventory);
        repository.Add(secondInventory);

        var service = new InventoryService(repository);

        // Act
        var results = service.GetAllInventories();

        // Assert
        Assert.Equal(2, results.Count);

        var firstResult = Assert.Single(
            results,
            result => result.ProductId == firstProductId);

        Assert.Equal(10m, firstResult.QuantityOnHand);
        Assert.Equal(5m, firstResult.MinimumStockLevel);
        Assert.Equal(InventoryStatus.Normal, firstResult.Status);

        var secondResult = Assert.Single(
            results,
            result => result.ProductId == secondProductId);

        Assert.Equal(8m, secondResult.QuantityOnHand);
        Assert.Equal(12m, secondResult.MinimumStockLevel);
        Assert.Equal(InventoryStatus.LowStock, secondResult.Status);
    }


    [Fact]
    public void GetLowStockInventories_WhenInventoriesHaveDifferentStatuses_ReturnsOnlyLowStockInventories()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();

        var normalProductId = Guid.NewGuid();
        var lowStockProductId = Guid.NewGuid();
        var outOfStockProductId = Guid.NewGuid();

        var normalInventory = new Inventory(normalProductId);
        normalInventory.IncreaseStock(20m);
        normalInventory.SetMinimumStockLevel(10m);

        var lowStockInventory = new Inventory(lowStockProductId);
        lowStockInventory.IncreaseStock(5m);
        lowStockInventory.SetMinimumStockLevel(10m);

        var outOfStockInventory = new Inventory(outOfStockProductId);
        outOfStockInventory.SetMinimumStockLevel(10m);

        repository.Add(normalInventory);
        repository.Add(lowStockInventory);
        repository.Add(outOfStockInventory);

        var service = new InventoryService(repository);

        // Act
        var results = service.GetLowStockInventories();

        // Assert
        var result = Assert.Single(results);

        Assert.Equal(lowStockProductId, result.ProductId);
        Assert.Equal(5m, result.QuantityOnHand);
        Assert.Equal(10m, result.MinimumStockLevel);
        Assert.Equal(InventoryStatus.LowStock, result.Status);
    }



    [Fact]
    public void GetLowStockInventories_WhenNoInventoriesExist_ReturnsEmptyCollection()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        // Act
        var results = service.GetLowStockInventories();

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void GetAllInventories_WhenNoInventoriesExist_ReturnsEmptyCollection()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();
        var service = new InventoryService(repository);

        // Act
        var results = service.GetAllInventories();

        // Assert
        Assert.Empty(results);
    }






    [Fact]
    public void GetLowStockInventories_WhenNoLowStockInventoryExists_ReturnsEmptyCollection()
    {
        // Arrange
        var repository = new InMemoryInventoryRepository();

        var inventory = new Inventory(Guid.NewGuid());
        inventory.IncreaseStock(20m);
        inventory.SetMinimumStockLevel(10m);

        repository.Add(inventory);

        var service = new InventoryService(repository);

        // Act
        var results = service.GetLowStockInventories();

        // Assert
        Assert.Empty(results);
    }
}
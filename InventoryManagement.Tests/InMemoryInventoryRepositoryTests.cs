using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;

namespace InventoryManagement.Tests;

public class InMemoryInventoryRepositoryTests
{
    [Fact]
    public void Add_WithValidInventory_ShouldPersistInventory()
    {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        Guid productId = Guid.NewGuid();
        Inventory inventory = new Inventory(productId);

        // Act
        repository.Add(inventory);

        // Assert
        Inventory? actual = repository.GetByProductId(productId);

        Assert.NotNull(actual);
        Assert.Equal(productId, actual.ProductId);
    }
    [Fact]
    public void GetByProductId_WithNonExistingProduct_ShouldReturnNull() {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        // Act
        Inventory? result = repository.GetByProductId(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Add_WithDuplicateProductId_ShouldThrowInvalidOperationException()
    {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        Guid productId = Guid.NewGuid();

        Inventory firstInventory = new Inventory(productId);
        Inventory secondInventory = new Inventory(productId);

        repository.Add(firstInventory);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => repository.Add(secondInventory)
        );

        // Assert
        Inventory? actual = repository.GetByProductId(productId);

        Assert.Same(firstInventory, actual);
    }

    [Fact]
    public void Add_WithNullInventory_ShouldThrowArgumentNullException() {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => repository.Add(null!)
            );

        // Assert
        Assert.Equal("inventory", exception.ParamName);
    }

    [Fact]
    public void Update_WithExistingInventory_ShouldReplaceStoredInventory()
    { // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        Guid productId = Guid.NewGuid();

        Inventory originalInventory = new Inventory(productId);
        repository.Add(originalInventory);

        Inventory updatedInventory = new Inventory(productId);
        updatedInventory.IncreaseStock(100m);
        updatedInventory.SetMinimumStockLevel(20m);

        // Act
        repository.Update(updatedInventory);

        // Assert
        Inventory? actual = repository.GetByProductId(productId);

        Assert.NotNull(actual);
        Assert.Equal(100m, actual.QuantityOnHand);
        Assert.Equal(20m, actual.MinimumStockLevel);
        Assert.Same(updatedInventory, actual);
    }

    [Fact]
    public void Update_WithNonExistingInventory_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        Inventory inventory = new Inventory(Guid.NewGuid());

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => repository.Update(inventory)
        );
    }



    [Fact]
    public void GetAll_WithMultipleInventories_ShouldReturnAllInventories()
    {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        Inventory firstInventory = new Inventory(Guid.NewGuid());
        Inventory secondInventory = new Inventory(Guid.NewGuid());
        Inventory thirdInventory = new Inventory(Guid.NewGuid());

        repository.Add(firstInventory);
        repository.Add(secondInventory);
        repository.Add(thirdInventory);

        // Act
        IReadOnlyList<Inventory> result = repository.GetAll();

        // Assert
        Assert.Equal(3, result.Count);

        Assert.Contains(firstInventory, result);
        Assert.Contains(secondInventory, result);
        Assert.Contains(thirdInventory, result);
    }

    [Fact]
    public void GetAll_WithEmptyRepository_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryInventoryRepository repository =
            new InMemoryInventoryRepository();

        // Act
        IReadOnlyList<Inventory> result = repository.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

}
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;

namespace InventoryManagement.Tests;

public class InMemoryStockMovementRepositoryTests
{
    [Fact]
    public void Add_WithValidMovement_ShouldPersistMovement()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement movement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        // Act
        repository.Add(movement);

        // Assert
        StockMovement? actual = repository.GetById(movement.Id);

        Assert.NotNull(actual);
        Assert.Same(movement, actual);
    }


    [Fact]
    public void Add_WithDuplicateMovement_ShouldThrowInvalidOperationException()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement movement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        repository.Add(movement);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => repository.Add(movement)
        );

        // Assert
        StockMovement? actual = repository.GetById(movement.Id);

        Assert.Same(movement, actual);
    }


    [Fact]
    public void Add_WithNullMovement_ShouldThrowArgumentNullException()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => repository.Add(null!)
            );

        // Assert
        Assert.Equal("movement", exception.ParamName);
    }


    [Fact]
    public void GetById_WithExistingMovement_ShouldReturnMovement()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement movement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        repository.Add(movement);

        // Act
        StockMovement? result = repository.GetById(movement.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Same(movement, result);
    }


    [Fact]
    public void GetById_WithNonExistingMovement_ShouldReturnNull()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        // Act
        StockMovement? result = repository.GetById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public void ExistsReversalFor_WithExistingReversal_ShouldReturnTrue()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        StockMovement reversal = StockMovement.CreateReversal(
            originalMovement,
            "Incorrect stock-in",
            Guid.NewGuid()
        );

        repository.Add(originalMovement);
        repository.Add(reversal);

        // Act
        bool result = repository.ExistsReversalFor(originalMovement.Id);

        // Assert
        Assert.True(result);
    }


    [Fact]
    public void ExistsReversalFor_WithoutReversal_ShouldReturnFalse()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement originalMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        repository.Add(originalMovement);

        // Act
        bool result = repository.ExistsReversalFor(originalMovement.Id);

        // Assert
        Assert.False(result);
    }


    [Fact]
    public void ExistsReversalFor_WithReversalOfAnotherMovement_ShouldReturnFalse()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        StockMovement firstMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            100m,
            Guid.NewGuid()
        );

        StockMovement secondMovement = StockMovement.CreateStockIn(
            Guid.NewGuid(),
            50m,
            Guid.NewGuid()
        );

        StockMovement reversal = StockMovement.CreateReversal(
            firstMovement,
            "Incorrect stock-in",
            Guid.NewGuid()
        );

        repository.Add(firstMovement);
        repository.Add(secondMovement);
        repository.Add(reversal);

        // Act
        bool result = repository.ExistsReversalFor(secondMovement.Id);

        // Assert
        Assert.False(result);
    }



    [Fact]
    public void GetByProductId_WithMultipleMovements_ShouldReturnMatchingMovements()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        Guid productId = Guid.NewGuid();

        StockMovement firstMovement = StockMovement.CreateStockIn(
            productId,
            100m,
            Guid.NewGuid()
        );

        StockMovement secondMovement = StockMovement.CreateStockOut(
            productId,
            20m,
            Guid.NewGuid()
        );

        repository.Add(firstMovement);
        repository.Add(secondMovement);

        // Act
        IReadOnlyList<StockMovement> result =
            repository.GetByProductId(productId);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(firstMovement, result);
        Assert.Contains(secondMovement, result);
    }


    [Fact]
    public void GetByProductId_ShouldNotReturnMovementsOfOtherProducts()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        Guid firstProductId = Guid.NewGuid();
        Guid secondProductId = Guid.NewGuid();

        StockMovement firstMovement = StockMovement.CreateStockIn(
            firstProductId,
            100m,
            Guid.NewGuid()
        );

        StockMovement secondMovement = StockMovement.CreateStockIn(
            secondProductId,
            50m,
            Guid.NewGuid()
        );

        repository.Add(firstMovement);
        repository.Add(secondMovement);

        // Act
        IReadOnlyList<StockMovement> result =
            repository.GetByProductId(firstProductId);

        // Assert
        Assert.Single(result);
        Assert.Contains(firstMovement, result);
    }


    [Fact]
    public void GetByProductId_WithNoMatchingMovements_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryStockMovementRepository repository =
            new InMemoryStockMovementRepository();

        // Act
        IReadOnlyList<StockMovement> result =
            repository.GetByProductId(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

}

using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;


namespace InventoryManagement.Tests;

public class ProductPackagingTests
{
    // -----------------------------
    // Test Helpers
    // -----------------------------

    private static BaseUnit GetValidBaseUnit()
    {
        return BaseUnit.Piece;
    }

    private static Product CreateProduct(bool isActive = true)
    {
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            GetValidBaseUnit()
        );

        if (!isActive)
        {
            product.Deactivate();
        }

        return product;
    }


    // -----------------------------
    // AddPackaging Tests
    // -----------------------------

    [Fact]
    public void AddPackaging_WithValidData_ShouldAddAndReturnPackaging()
    {
        // Arrange
        Product product = CreateProduct();

        // Act
        ProductPackaging result = product.AddPackaging(
            "  Carton  ",
            10
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.ProductId);
        Assert.Equal("Carton", result.Name);
        Assert.Equal(10, result.BaseUnitQuantity);
        Assert.True(result.IsActive);
        
        ProductPackaging actual = Assert.Single(product.Packagings);

        Assert.Equal(result.Id, actual.Id);
    }


    [Fact]
    public void AddPackaging_WithInactiveProduct_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Product product = CreateProduct(isActive: false);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.AddPackaging("Carton", 10)
        );

        // Assert
        Assert.Empty(product.Packagings);
    }


    [Fact]
    public void AddPackaging_WithDuplicateActiveName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging existingPackaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.AddPackaging("CARTON", 20)
        );

        // Assert
        
        ProductPackaging actual = Assert.Single(product.Packagings);

        Assert.Equal(existingPackaging.Id, actual.Id);

        Assert.True(existingPackaging.IsActive);
    }


    [Fact]
    public void AddPackaging_WithInactivePackagingName_ShouldAllowAddingNewPackaging()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        product.DeactivatePackaging(oldPackaging.Id);

        // Act
        ProductPackaging newPackaging =
            product.AddPackaging("CARTON", 12);

        // Assert
        Assert.Equal(2, product.Packagings.Count);

        Assert.False(oldPackaging.IsActive);
        Assert.True(newPackaging.IsActive);

        Assert.NotEqual(oldPackaging.Id, newPackaging.Id);
        Assert.Equal("CARTON", newPackaging.Name);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void AddPackaging_WithInvalidName_ShouldThrowArgumentException(
        string? name)
    {
        // Arrange
        Product product = CreateProduct();

        // Act
        Assert.Throws<ArgumentException>(
            () => product.AddPackaging(name!, 10)
        );

        // Assert
        Assert.Empty(product.Packagings);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddPackaging_WithNonPositiveQuantity_ShouldThrowArgumentOutOfRangeException(
        int quantity)
    {
        // Arrange
        Product product = CreateProduct();

        // Act
        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.AddPackaging("Carton", quantity)
        );

        // Assert
        Assert.Empty(product.Packagings);
    }


    // -----------------------------
    // DeactivatePackaging Tests
    // -----------------------------

    [Fact]
    public void DeactivatePackaging_WithExistingId_ShouldDeactivatePackaging()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        product.DeactivatePackaging(packaging.Id);

        // Assert
        Assert.False(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void DeactivatePackaging_CalledMultipleTimes_ShouldRemainInactive()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        product.DeactivatePackaging(packaging.Id);
        product.DeactivatePackaging(packaging.Id);
        product.DeactivatePackaging(packaging.Id);

        // Assert
        Assert.False(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void DeactivatePackaging_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentException>(
            () => product.DeactivatePackaging(Guid.Empty)
        );

// Assert
        Assert.True(packaging.IsActive);
    }


    [Fact]
    public void DeactivatePackaging_WithNonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        Guid nonExistingId = Guid.NewGuid();

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => product.DeactivatePackaging(nonExistingId)
        );

        // Assert
        Assert.True(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void DeactivatePackaging_WithAnotherProductsPackaging_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        Product product1 = CreateProduct();
        Product product2 = CreateProduct();

        ProductPackaging packaging =
            product2.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => product1.DeactivatePackaging(packaging.Id)
        );

        // Assert
        Assert.True(packaging.IsActive);
        Assert.Empty(product1.Packagings);
        Assert.Single(product2.Packagings);
    }
    
    [Fact]
    public void DeactivateProduct_ShouldPreservePackagingActivationStates()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging activePackaging =
            product.AddPackaging("Pack", 5);

        ProductPackaging inactivePackaging =
            product.AddPackaging("Carton", 10);

        product.DeactivatePackaging(inactivePackaging.Id);

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);

        Assert.Equal(2, product.Packagings.Count);

        Assert.Contains(
            product.Packagings,
            p => p.Id == activePackaging.Id && p.IsActive
        );

        Assert.Contains(
            product.Packagings,
            p => p.Id == inactivePackaging.Id && !p.IsActive
        );
    }
    
    
    [Fact]
    public void DeactivatePackaging_WhenProductIsInactive_ShouldAllowDeactivation()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        Guid packagingId = packaging.Id;

        product.Deactivate();

        // Act
        product.DeactivatePackaging(packagingId);

        // Assert
        ProductPackaging actual = Assert.Single(product.Packagings);

        Assert.False(product.IsActive);
        Assert.Equal(packagingId, actual.Id);
        Assert.False(actual.IsActive);
    }


    // -----------------------------
    // RenamePackaging Tests
    // -----------------------------

    [Fact]
    public void RenamePackaging_WithValidName_ShouldUpdatePackagingName()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        Guid originalId = packaging.Id;
        Guid originalProductId = packaging.ProductId;
        decimal originalQuantity = packaging.BaseUnitQuantity;

        // Act
        product.RenamePackaging(
            packaging.Id,
            "  Large Carton  "
        );

        // Assert
        Assert.Equal("Large Carton", packaging.Name);

        Assert.Equal(originalId, packaging.Id);
        Assert.Equal(originalProductId, packaging.ProductId);
        Assert.Equal(originalQuantity, packaging.BaseUnitQuantity);

        Assert.True(packaging.IsActive);
        ProductPackaging actual = Assert.Single(product.Packagings);

        Assert.Equal(packaging.Id, actual.Id);
    }


    [Fact]
    public void RenamePackaging_WithSameName_ShouldNotThrowException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        product.RenamePackaging(packaging.Id, "CARTON");

        // Assert
        Assert.Equal("CARTON", packaging.Name);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void RenamePackaging_WithDuplicateActiveName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging1 =
            product.AddPackaging("Carton", 10);

        ProductPackaging packaging2 =
            product.AddPackaging("Pallet", 100);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.RenamePackaging(
                packaging2.Id,
                "CARTON"
            )
        );

        // Assert
        Assert.Equal("Carton", packaging1.Name);
        Assert.Equal("Pallet", packaging2.Name);

        Assert.True(packaging1.IsActive);
        Assert.True(packaging2.IsActive);

        Assert.Equal(2, product.Packagings.Count);
    }


    [Fact]
    public void RenamePackaging_WithInactiveDuplicateName_ShouldAllowRenaming()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging1 =
            product.AddPackaging("Carton", 10);

        ProductPackaging packaging2 =
            product.AddPackaging("Pallet", 100);

        product.DeactivatePackaging(packaging2.Id);

        // Act
        product.RenamePackaging(packaging1.Id, "Pallet");

        // Assert
        Assert.Equal("Pallet", packaging1.Name);

        Assert.True(packaging1.IsActive);
        Assert.False(packaging2.IsActive);

        Assert.Equal(2, product.Packagings.Count);
    }


    [Fact]
    public void RenamePackaging_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentException>(
            () => product.RenamePackaging(Guid.Empty, "Large Carton")
        );

// Assert
        Assert.Equal("Carton", packaging.Name);
    }


    [Fact]
    public void RenamePackaging_WithNonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => product.RenamePackaging(
                Guid.NewGuid(),
                "Large Carton"
            )
        );

        // Assert
        Assert.Equal("Carton", packaging.Name);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void RenamePackaging_WithInvalidName_ShouldThrowArgumentException(
        string? newName)
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentException>(
            () => product.RenamePackaging(
                packaging.Id,
                newName!
            )
        );

        // Assert
        Assert.Equal("Carton", packaging.Name);
        Assert.True(packaging.IsActive);
    }
    
    
    [Fact]
    public void RenamePackaging_WhenProductIsInactive_ShouldAllowRenaming()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        Guid packagingId = packaging.Id;

        product.Deactivate();

        // Act
        product.RenamePackaging(packagingId, "Large Carton");

        // Assert
        ProductPackaging actual = Assert.Single(product.Packagings);

        Assert.False(product.IsActive);
        Assert.Equal("Large Carton", actual.Name);
        Assert.Equal(packagingId, actual.Id);
        Assert.Equal(10, actual.BaseUnitQuantity);
        Assert.True(actual.IsActive);
    }
    
    [Fact]
    public void RenameInactivePackaging_WithDuplicateActiveName_ShouldAllowRenaming()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging activePackaging =
            product.AddPackaging("Carton", 10);

        ProductPackaging inactivePackaging =
            product.AddPackaging("Pallet", 100);

        product.DeactivatePackaging(inactivePackaging.Id);

        // Act
        product.RenamePackaging(inactivePackaging.Id, "CARTON");

        // Assert
        Assert.Equal(2, product.Packagings.Count);

        Assert.Contains(
            product.Packagings,
            p => p.Id == activePackaging.Id &&
                 p.Name == "Carton" &&
                 p.IsActive
        );

        Assert.Contains(
            product.Packagings,
            p => p.Id == inactivePackaging.Id &&
                 p.Name == "CARTON" &&
                 !p.IsActive
        );
    }
    


    // -----------------------------
    // ReplacePackaging Tests
    // -----------------------------

    [Fact]
    public void ReplacePackaging_WithValidData_ShouldReplaceOldPackaging()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        // Act
        ProductPackaging newPackaging = product.ReplacePackaging(
            oldPackaging.Id,
            "Carton",
            12
        );

        // Assert
        Assert.NotNull(newPackaging);

        Assert.NotEqual(oldPackaging.Id, newPackaging.Id);

        Assert.Equal(product.Id, newPackaging.ProductId);
        Assert.Equal("Carton", newPackaging.Name);
        Assert.Equal(12, newPackaging.BaseUnitQuantity);

        Assert.False(oldPackaging.IsActive);
        Assert.True(newPackaging.IsActive);

        Assert.Equal(2, product.Packagings.Count);

        Assert.Contains(
            product.Packagings,
            p => p.Id == oldPackaging.Id
        );

        Assert.Contains(
            product.Packagings,
            p => p.Id == newPackaging.Id
        );
    }


    [Fact]
    public void ReplacePackaging_WithInactiveProduct_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        product.Deactivate();

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.ReplacePackaging(
                packaging.Id,
                "Large Carton",
                12
            )
        );

        // Assert
        Assert.True(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void ReplacePackaging_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentException>(
            () => product.ReplacePackaging(
                Guid.Empty,
                "Large Carton",
                12
            )
        );

        // Assert
        Assert.True(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void ReplacePackaging_WithNonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => product.ReplacePackaging(
                Guid.NewGuid(),
                "Large Carton",
                12
            )
        );

        // Assert
        Assert.True(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void ReplacePackaging_WithInactiveOldPackaging_ShouldThrowInvalidOperationException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        product.DeactivatePackaging(packaging.Id);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.ReplacePackaging(
                packaging.Id,
                "Large Carton",
                12
            )
        );

        // Assert
        Assert.False(packaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Fact]
    public void ReplacePackaging_WithDuplicateActiveName_ShouldThrowAndKeepOldPackagingActive()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        ProductPackaging anotherPackaging =
            product.AddPackaging("Pallet", 100);

        // Act
        Assert.Throws<InvalidOperationException>(
            () => product.ReplacePackaging(
                oldPackaging.Id,
                "Pallet",
                12
            )
        );

        // Assert
        Assert.True(oldPackaging.IsActive);
        Assert.True(anotherPackaging.IsActive);

        Assert.Equal("Carton", oldPackaging.Name);
        Assert.Equal("Pallet", anotherPackaging.Name);

        Assert.Equal(2, product.Packagings.Count);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ReplacePackaging_WithInvalidName_ShouldThrowAndKeepOldPackagingActive(
        string? newName)
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentException>(
            () => product.ReplacePackaging(
                oldPackaging.Id,
                newName!,
                12
            )
        );

        // Assert
        Assert.True(oldPackaging.IsActive);
        Assert.Single(product.Packagings);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReplacePackaging_WithNonPositiveQuantity_ShouldThrowAndKeepOldPackagingActive(
        int newQuantity)
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        // Act
        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.ReplacePackaging(
                oldPackaging.Id,
                "Large Carton",
                newQuantity
            )
        );

        // Assert
        Assert.True(oldPackaging.IsActive);
        Assert.Single(product.Packagings);
    }
}
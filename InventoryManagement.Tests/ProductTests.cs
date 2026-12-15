using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Xunit;

namespace InventoryManagement.Tests;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        Guid categoryId = Guid.NewGuid();

        // Act
        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump ",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("PUMP-001", product.Sku);
        Assert.Equal("Industrial Pump", product.Name);
        Assert.Equal("Industrial water pump", product.Description);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal(BaseUnit.Piece, product.BaseUnit);
        Assert.True(product.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Constructor_WithInvalidSku_ShouldThrowArgumentException(string? sku)
    {
        Guid categoryId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new Product(
            sku!,
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        ));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrowArgumentException(String? name)
    {
        Guid categoryId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() =>
            new Product("PUMP-001",
                name!,
                categoryId,
                BaseUnit.Piece)
        );
    }

    [Fact]
    public void Constructor_WithInvalidCategoryID_ShouldThrowArgumentException() {
        Guid categoryId = Guid.Empty;
        Assert.Throws<ArgumentException>(() => new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        ));

    }

    [Fact]
    public void Constructor_WithUnknownBaseUnit_ShouldThrowArgumentException()
    {
        Guid categoryId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Unknown
        ));
    }

    [Fact]
    public void Constructor_WithInvalidBaseUnit_ShouldThrowArgumentException()
    {
        Guid categoryId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            (BaseUnit)99
        ));
    }
    
    [Fact]
    public void Constructor_WithoutDescription_ShouldCreateProductWithNullDescription() {
        Guid categoryId = Guid.NewGuid();
        
        // Act
        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump ",
            categoryId,
            BaseUnit.Piece
        );

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("PUMP-001", product.Sku);
        Assert.Equal("Industrial Pump", product.Name);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal(BaseUnit.Piece, product.BaseUnit);
        Assert.True(product.IsActive);
        Assert.Null(product.Description);
    }
    
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithNullOrWhitespaceDescription_ShouldSetDescriptionToNull(string? description)
    {
        // Arrange
        Guid categoryId = Guid.NewGuid();

        // Act
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            description
        );

        // Assert
        Assert.Null(product.Description);
    }
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Rename_WithNullOrWhitespaceName_ShouldThrowArgumentException(string? newName) {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        Assert.Throws<ArgumentException>(() => product.Rename(newName!));
        Assert.Equal("Industrial Pump", product.Name);
   } 
    
    
    [Fact]
    public void Rename_WithValidName_ShouldRenameProduct()
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        product.Rename(" Electric Pump ");
        
        Assert.Equal("Electric Pump", product.Name);
    }

    [Fact]
    public void UpdateDescription_WithValidDescription_ShouldUpdateDescription()
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        product.UpdateDescription(" Industrial Electric pump ");
        
        Assert.Equal("Industrial Electric pump", product.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void UpdateDescription_WithNullOrWhitespace_ShouldSetDescriptionToNull(string? description)
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        Assert.Equal("Industrial water pump", product.Description);
        
        product.UpdateDescription(description);
        Assert.Null(product.Description);
    }
    
    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse() {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        product.Deactivate();
        
        Assert.False(product.IsActive);
    }
    
    
    [Fact]
    public void Activate_ShouldSetIsActiveToTrue() {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        Assert.True(product.IsActive);
        
        product.Deactivate();
        Assert.False(product.IsActive);
        
        product.Activate();
        Assert.True(product.IsActive);
    }
    
    
    [Fact]
    public void Deactivate_CalledMultipleTimes_ShouldRemainInactive() {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        Assert.True(product.IsActive);
        
        product.Deactivate();
        product.Deactivate();
        product.Deactivate();
        
        Assert.False(product.IsActive);
    }
    
    [Fact]
    public void Activate_CalledMultipleTimes_ShouldRemainActive() {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        Assert.True(product.IsActive);
        
        product.Deactivate();
        
        Assert.False(product.IsActive);
        product.Activate();
        product.Activate();
        Assert.True(product.IsActive);
    }
    
    [Fact]
    public void Equals_WithSameObject_ShouldReturnTrue() {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            " PUMP-001 ",
            " Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            " Industrial water pump "
        );
        
        Assert.True(product.Equals(product));
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        Guid categoryId = Guid.NewGuid();

        Product? product1 = null;

        Product product2 = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            "Industrial water pump"
        );

        // Act & Assert
        Assert.False(product2.Equals(product1));
    }
    [Fact]
    public void Equals_WithDifferentProducts_ShouldReturnFalse()
    {
        Guid categoryId = Guid.NewGuid();

        Product product1 = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        );

        Product product2 = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        );

        Assert.NotEqual(product1.Id, product2.Id);
        Assert.False(product1.Equals(product2));
    }
    
    [Fact]
    public void Equals_WithDifferentObjectType_ShouldReturnFalse()
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        );

        object other = new object();

        Assert.False(product.Equals(other));
    }
    
    [Fact]
    public void Equals_WithNullObject_ShouldReturnFalse()
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        );

        Assert.False(product.Equals((object?)null));
    }
    

    [Fact]
    public void GetHashCode_ShouldRemainUnchanged_WhenProductPropertiesChange()
    {
        Guid categoryId = Guid.NewGuid();

        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece,
            "Industrial water pump"
        );

        int originalHashCode = product.GetHashCode();

        product.Rename("New Industrial Pump");
        product.UpdateDescription("Updated description");
        product.Deactivate();

        int updatedHashCode = product.GetHashCode();

        Assert.Equal(originalHashCode, updatedHashCode);
    }
}
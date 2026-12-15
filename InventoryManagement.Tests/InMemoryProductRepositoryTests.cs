using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Xunit;

namespace InventoryManagement.Tests;

public class InMemoryProductRepositoryTests
{
    private static Product CreateProduct(string sku = "PUMP-001")
    {
        return new Product(
            sku,
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );
    }

    private static Product CreateProduct(string sku, Guid categoryId)
    {
        return new Product(
            sku,
            "Industrial Pump",
            categoryId,
            BaseUnit.Piece
        );
    }


    private static Product CreateProductWithName(
        string sku,
        string name)
    {
        return new Product(
            sku,
            name,
            Guid.NewGuid(),
            BaseUnit.Piece
        );
    }

    // -----------------------------
    // Add Tests
    // -----------------------------

    [Fact]
    public void Add_WithValidProduct_ShouldMakeProductRetrievable()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct();

        // Act
        repository.Add(product);

        // Assert
        Product? resultById = repository.GetById(product.Id);
        Product? resultBySku = repository.GetBySku(product.Sku);

        Assert.NotNull(resultById);
        Assert.NotNull(resultBySku);

        Assert.Equal(product.Id, resultById.Id);
        Assert.Equal(product.Id, resultBySku.Id);

        Assert.Single(repository.GetAll());
    }


    [Fact]
    public void Add_WithNullProduct_ShouldThrowArgumentNullException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() => repository.Add(null!)
            );

        // Assert
        Assert.Equal("product", exception.ParamName);
        Assert.Empty(repository.GetAll());
    }


    [Fact]
    public void Add_WithDuplicateSku_ShouldThrowInvalidOperationException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product existingProduct = CreateProduct("PUMP-001");

        Product newProduct = CreateProduct("PUMP-001");

        repository.Add(existingProduct);

        // Act
        Assert.Throws<InvalidOperationException>(() => repository.Add(newProduct)
        );

        // Assert
        Product? result = repository.GetBySku("PUMP-001");

        Assert.NotNull(result);
        Assert.Equal(existingProduct.Id, result.Id);
        Assert.Single(repository.GetAll());
    }


    [Fact]
    public void Add_WithCaseInsensitiveDuplicateSku_ShouldThrowInvalidOperationException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product existingProduct = CreateProduct("PUMP-001");
        Product newProduct = CreateProduct("pump-001");

        repository.Add(existingProduct);

        // Act
        Assert.Throws<InvalidOperationException>(() => repository.Add(newProduct)
        );

        // Assert
        Product? result = repository.GetBySku("PUMP-001");

        Assert.NotNull(result);
        Assert.Equal(existingProduct.Id, result.Id);
        Assert.Single(repository.GetAll());
    }


    // -----------------------------
// GetBySku Tests
// -----------------------------

    [Fact]
    public void GetBySku_WithExistingSku_ShouldReturnMatchingProduct()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct("PUMP-001");

        repository.Add(product);

        // Act
        Product? result = repository.GetBySku("PUMP-001");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("PUMP-001", result.Sku);
    }


    [Fact]
    public void GetBySku_WithNonExistingSku_ShouldReturnNull()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct("PUMP-001");

        repository.Add(product);

        // Act
        Product? result = repository.GetBySku("MOTOR-001");

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public void GetBySku_WhenRepositoryIsEmpty_ShouldReturnNull()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        Product? result = repository.GetBySku("PUMP-001");

        // Assert
        Assert.Null(result);
    }


    [Theory]
    [InlineData("pump-001")]
    [InlineData("PUMP-001")]
    [InlineData("PuMp-001")]
    [InlineData("pUmP-001")]
    public void GetBySku_ShouldIgnoreCase(string sku)
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct("PUMP-001");

        repository.Add(product);

        // Act
        Product? result = repository.GetBySku(sku);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
    }


    [Fact]
    public void GetBySku_WithSurroundingWhitespace_ShouldReturnMatchingProduct()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct("PUMP-001");

        repository.Add(product);

        // Act
        Product? result = repository.GetBySku("  PUMP-001  ");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
    }


    [Fact]
    public void GetBySku_WithPartialSku_ShouldReturnNull()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        repository.Add(CreateProduct("PUMP-001"));

        // Act
        Product? result = repository.GetBySku("PUMP");

        // Assert
        Assert.Null(result);
    }


    [Fact]
    public void GetBySku_WithMultipleProducts_ShouldReturnCorrectProduct()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product1 = CreateProduct("PUMP-001");
        Product product2 = CreateProduct("MOTOR-001");
        Product product3 = CreateProduct("CABLE-001");

        repository.Add(product1);
        repository.Add(product2);
        repository.Add(product3);

        // Act
        Product? result = repository.GetBySku("MOTOR-001");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product2.Id, result.Id);
        Assert.Equal("MOTOR-001", result.Sku);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void GetBySku_WithInvalidSku_ShouldThrowArgumentException(
        string? sku)
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(() => repository.GetBySku(sku!)
        );

        // Assert
        Assert.Equal("sku", exception.ParamName);
    }


    // -----------------------------
// GetByCategoryId Tests
// -----------------------------

    [Fact]
    public void GetByCategoryId_WithExistingCategory_ShouldReturnMatchingProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Guid categoryId = Guid.NewGuid();

        Product product1 = CreateProduct("PUMP-001", categoryId);
        Product product2 = CreateProduct("PUMP-002", categoryId);

        repository.Add(product1);
        repository.Add(product2);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetByCategoryId(categoryId);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(
            new[] { product1.Id, product2.Id }.OrderBy(id => id),
            result.Select(product => product.Id).OrderBy(id => id)
        );
    }


    [Fact]
    public void GetByCategoryId_ShouldExcludeProductsFromOtherCategories()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Guid categoryId1 = Guid.NewGuid();
        Guid categoryId2 = Guid.NewGuid();

        Product product1 = CreateProduct("PUMP-001", categoryId1);
        Product product2 = CreateProduct("MOTOR-001", categoryId2);

        repository.Add(product1);
        repository.Add(product2);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetByCategoryId(categoryId1);

        // Assert
        Assert.Single(result);
        Assert.Equal(product1.Id, result.Single().Id);
    }


    [Fact]
    public void GetByCategoryId_WithCategoryWithoutProducts_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Guid existingCategoryId = Guid.NewGuid();
        Guid categoryIdWithoutProducts = Guid.NewGuid();

        repository.Add(
            CreateProduct("PUMP-001", existingCategoryId)
        );

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetByCategoryId(categoryIdWithoutProducts);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void GetByCategoryId_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Guid categoryId = Guid.NewGuid();

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetByCategoryId(categoryId);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void GetByCategoryId_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(() => repository.GetByCategoryId(Guid.Empty)
        );

        // Assert
        Assert.Equal("categoryId", exception.ParamName);
    }


    [Fact]
    public void GetByCategoryId_ShouldIncludeInactiveProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Guid categoryId = Guid.NewGuid();

        Product activeProduct =
            CreateProduct("PUMP-001", categoryId);

        Product inactiveProduct =
            CreateProduct("PUMP-002", categoryId);

        inactiveProduct.Deactivate();

        repository.Add(activeProduct);
        repository.Add(inactiveProduct);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetByCategoryId(categoryId);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Contains(
            result,
            product => product.Id == activeProduct.Id
        );

        Assert.Contains(
            result,
            product => product.Id == inactiveProduct.Id
        );
    }


    // -----------------------------
// GetActiveProducts Tests
// -----------------------------

    [Fact]
    public void GetActiveProducts_WithActiveAndInactiveProducts_ShouldReturnOnlyActiveProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product1 = CreateProduct("PUMP-001");
        Product product2 = CreateProduct("PUMP-002");
        Product product3 = CreateProduct("PUMP-003");

        product2.Deactivate();

        repository.Add(product1);
        repository.Add(product2);
        repository.Add(product3);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetActiveProducts();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Contains(result, p => p.Id == product1.Id);
        Assert.Contains(result, p => p.Id == product3.Id);

        Assert.DoesNotContain(result, p => p.Id == product2.Id);
    }


    [Fact]
    public void GetActiveProducts_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetActiveProducts();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void GetActiveProducts_WhenAllProductsAreInactive_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product1 = CreateProduct("PUMP-001");
        Product product2 = CreateProduct("PUMP-002");

        product1.Deactivate();
        product2.Deactivate();

        repository.Add(product1);
        repository.Add(product2);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetActiveProducts();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void GetActiveProducts_WhenAllProductsAreActive_ShouldReturnAllProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product1 = CreateProduct("PUMP-001");
        Product product2 = CreateProduct("PUMP-002");

        repository.Add(product1);
        repository.Add(product2);

        // Act
        IReadOnlyCollection<Product> result =
            repository.GetActiveProducts();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Contains(result, p => p.Id == product1.Id);
        Assert.Contains(result, p => p.Id == product2.Id);
    }


    // -----------------------------
// SearchByName Tests
// -----------------------------

    [Fact]
    public void SearchByName_WithPartialName_ShouldReturnMatchingProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product1 = CreateProductWithName(
            "PUMP-001", "Industrial Pump");

        Product product2 = CreateProductWithName(
            "PUMP-002", "Water Pump");

        Product product3 = CreateProductWithName(
            "MOTOR-001", "Electric Motor");

        repository.Add(product1);
        repository.Add(product2);
        repository.Add(product3);

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName("Pump");

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Contains(result, p => p.Id == product1.Id);
        Assert.Contains(result, p => p.Id == product2.Id);
        Assert.DoesNotContain(result, p => p.Id == product3.Id);
    }


    [Theory]
    [InlineData("pump")]
    [InlineData("PUMP")]
    [InlineData("PuMp")]
    public void SearchByName_ShouldIgnoreCase(string searchTerm)
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProductWithName(
            "PUMP-001", "Industrial Pump");

        repository.Add(product);

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName(searchTerm);

        // Assert
        Assert.Single(result);
        Assert.Equal(product.Id, result.Single().Id);
    }


    [Fact]
    public void SearchByName_WithSurroundingWhitespace_ShouldReturnMatchingProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProductWithName(
            "PUMP-001", "Industrial Pump");

        repository.Add(product);

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName("  Pump  ");

        // Assert
        Assert.Single(result);
        Assert.Equal(product.Id, result.Single().Id);
    }


    [Fact]
    public void SearchByName_WithNonMatchingTerm_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        repository.Add(
            CreateProductWithName("PUMP-001", "Industrial Pump")
        );

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName("Laptop");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void SearchByName_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName("Pump");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }


    [Fact]
    public void SearchByName_ShouldIncludeInactiveProducts()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product activeProduct = CreateProductWithName(
            "PUMP-001", "Industrial Pump");

        Product inactiveProduct = CreateProductWithName(
            "PUMP-002", "Water Pump");

        inactiveProduct.Deactivate();

        repository.Add(activeProduct);
        repository.Add(inactiveProduct);

        // Act
        IReadOnlyCollection<Product> result =
            repository.SearchByName("Pump");

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Contains(result, p => p.Id == activeProduct.Id);
        Assert.Contains(result, p => p.Id == inactiveProduct.Id);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void SearchByName_WithInvalidSearchTerm_ShouldThrowArgumentException(
        string? searchTerm)
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        // Act
        Assert.Throws<ArgumentException>(() => repository.SearchByName(searchTerm!)
        );
    }


    // -----------------------------
// Update Tests
// -----------------------------

    [Fact]
    public void Update_WithNullProduct_ShouldThrowArgumentNullException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product existingProduct = CreateProduct("PUMP-001");

        repository.Add(existingProduct);

        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => repository.Update(null!)
            );

        // Assert
        Assert.Equal("product", exception.ParamName);

        Assert.Single(repository.GetAll());

        Product? result = repository.GetById(existingProduct.Id);

        Assert.NotNull(result);
        Assert.Equal("PUMP-001", result.Sku);
    }
    
    
    [Fact]
    public void Update_WithNonExistingProduct_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product existingProduct = CreateProduct("PUMP-001");
        Product nonExistingProduct = CreateProduct("MOTOR-001");

        repository.Add(existingProduct);

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => repository.Update(nonExistingProduct)
        );

        // Assert
        Assert.Single(repository.GetAll());

        Assert.NotNull(repository.GetById(existingProduct.Id));

        Assert.Null(repository.GetById(nonExistingProduct.Id));
    }
    
    
    
    
    [Fact]
    public void Update_WithExistingProduct_ShouldCompleteSuccessfully()
    {
        // Arrange
        InMemoryProductRepository repository =
            new InMemoryProductRepository();

        Product product = CreateProduct("PUMP-001");

        repository.Add(product);

        product.Rename("Updated Industrial Pump");

        // Act
        repository.Update(product);

        // Assert
        Product? result = repository.GetById(product.Id);

        Assert.NotNull(result);
        Assert.Equal("Updated Industrial Pump", result.Name);
        Assert.Equal("PUMP-001", result.Sku);

        Assert.Single(repository.GetAll());
    }

}
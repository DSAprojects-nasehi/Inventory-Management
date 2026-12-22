using InventoryManagement.Application.DTOs.Products;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Xunit;

namespace InventoryManagement.Tests;

public class ProductServiceTests
{
    private readonly InMemoryProductRepository _productRepository;
    private readonly InMemoryCategoryRepository _categoryRepository;
    private readonly ProductService _productService;
    private readonly InMemoryInventoryRepository _inventoryRepository;

    public ProductServiceTests()
    {
        _productRepository = new InMemoryProductRepository();
        _categoryRepository = new InMemoryCategoryRepository();
        _inventoryRepository = new InMemoryInventoryRepository();

        _productService = new ProductService(
            _productRepository,
            _categoryRepository,
            _inventoryRepository
            );
    }

    private static CreateProductRequest CreateRequest(
        Guid categoryId,
        string sku = "PUMP-001",
        string name = "Industrial Pump",
        BaseUnit baseUnit = BaseUnit.Piece,
        string? description = "Industrial water pump")
    {
        return new CreateProductRequest(
            sku,
            name,
            categoryId,
            baseUnit,
            description
        );
    }
    [Fact]
    public void Constructor_WithNullProductRepository_ShouldThrowArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new ProductService(
                null!,
                new InMemoryCategoryRepository(),
                new InMemoryInventoryRepository()
            )
        );

        Assert.Equal("productRepository", exception.ParamName);
    }
    [Fact]
    public void Constructor_WithNullCategoryRepository_ShouldThrowArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new ProductService(
                new InMemoryProductRepository(),
                null!,
                new InMemoryInventoryRepository()
            )
        );

        Assert.Equal("categoryRepository", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullInventoryRepository_ShouldThrowArgumentNullException()
    {
        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => new ProductService(
                new InMemoryProductRepository(),
                new InMemoryCategoryRepository(),
                null!
            )
        );

        // Assert
        Assert.Equal("inventoryRepository", exception.ParamName);
    }

    [Fact]
    public void CreateProduct_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Act
        ArgumentNullException e = Assert.Throws<ArgumentNullException>(
            () => _productService.CreateProduct(null!)
        );

        Assert.Equal("request", e.ParamName);
    }

    [Fact]
    public void CreateProduct_WithNonExistingCategory_ShouldThrowCategoryNotFoundException()
    {
        // Arrange
        Guid categoryId = Guid.NewGuid();

        CreateProductRequest request = CreateRequest(categoryId);

        // Act
        CategoryNotFoundException exception =
            Assert.Throws<CategoryNotFoundException>(
                () => _productService.CreateProduct(request)
            );

        // Assert
        Assert.Equal(categoryId, exception.CategoryId);
        Assert.Empty(_productRepository.GetAll());
        Assert.Empty(_inventoryRepository.GetAll());
    }

    [Fact]
    public void CreateProduct_WithInactiveCategory_ShouldThrowInactiveCategoryException()
    {
        // Arrange
        Category category = new Category("Pumps");

        category.Deactivate();

        _categoryRepository.Add(category);

        CreateProductRequest request = CreateRequest(category.Id);

        // Act
        InactiveCategoryException e = Assert.Throws<InactiveCategoryException>(
            () => _productService.CreateProduct(request)
        );

        // Assert
        Assert.Empty(_productRepository.GetAll());
        Assert.Equal(category.Id, e.CategoryId);
        Assert.Empty(_inventoryRepository.GetAll());
    }



    [Fact]
    public void CreateProduct_WithValidData_ShouldPersistProductAndReturnResult()
    {
        // Arrange
        Category category = new Category("Pumps");
        _categoryRepository.Add(category);

        CreateProductRequest request = CreateRequest(category.Id);

        // Act
        CreateProductResult result =
            _productService.CreateProduct(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.ProductId);
        Assert.Equal("PUMP-001", result.Sku);
        Assert.Equal("Industrial Pump", result.Name);

        Product? savedProduct =
            _productRepository.GetById(result.ProductId);

        Assert.NotNull(savedProduct);
        Assert.Equal(result.ProductId, savedProduct.Id);
        Assert.Equal(request.Sku, savedProduct.Sku);
        Assert.Equal(request.Name, savedProduct.Name);
        Assert.Equal(category.Id, savedProduct.CategoryId);

        Assert.Single(_productRepository.GetAll());

        Assert.Equal(request.BaseUnit, savedProduct.BaseUnit);
        Assert.Equal(request.Description, savedProduct.Description);
        Assert.True(savedProduct.IsActive);
        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal(BaseUnit.Piece, result.BaseUnit);
        Assert.Equal("Industrial water pump", result.Description);
        // Assert Initial Inventory
        Inventory? savedInventory =
            _inventoryRepository.GetByProductId(result.ProductId);

        Assert.NotNull(savedInventory);

        Assert.Equal(result.ProductId, savedInventory.ProductId);
        Assert.Equal(0m, savedInventory.QuantityOnHand);
        Assert.Equal(0m, savedInventory.MinimumStockLevel);
        Assert.Equal(InventoryStatus.OutOfStock, savedInventory.Status);

        Assert.Single(_inventoryRepository.GetAll());
    }



    [Fact]
    public void CreateProduct_WithDuplicateSku_ShouldThrowDuplicateProductSkuException()
    {
        // Arrange
        Category category = new Category("Pumps");
        _categoryRepository.Add(category);

        Product existingProduct = new Product(
            "PUMP-001",
            "Existing Pump",
            category.Id,
            BaseUnit.Piece
        );

        _productRepository.Add(existingProduct);

        CreateProductRequest request = CreateRequest(
            category.Id,
            sku: "pump-001"
        );

        // Act
        DuplicateProductSkuException exception =
            Assert.Throws<DuplicateProductSkuException>(
                () => _productService.CreateProduct(request)
            );

        // Assert
        Assert.Equal("pump-001", exception.Sku);

        Assert.Single(_productRepository.GetAll());

        Product? savedProduct =
            _productRepository.GetById(existingProduct.Id);

        Assert.NotNull(savedProduct);
        Assert.Equal("Existing Pump", savedProduct.Name);
        Assert.Equal("PUMP-001", savedProduct.Sku);
        Assert.Empty(_inventoryRepository.GetAll());
    }



    // Rename Product tests

    [Fact]
    public void RenameProduct_WithExistingProductAndValidName_ShouldUpdateProductName()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        _productRepository.Add(product);

        // Act
        _productService.RenameProduct(
            product.Id,
            "Heavy Industrial Pump"
        );

        // Assert
        Product? updatedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(updatedProduct);
        Assert.Equal("Heavy Industrial Pump", updatedProduct.Name);
        Assert.Equal(product.Id, updatedProduct.Id);
        Assert.Equal("PUMP-001", updatedProduct.Sku);
    }



    [Fact]
    public void RenameProduct_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _productService.RenameProduct(
                    productId,
                    "New Product Name"
                )
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }



    [Fact]
    public void RenameProduct_WithEmptyId_ShouldThrowArgumentException()
    {
        // Arrange
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _productService.RenameProduct(
                Guid.Empty,
                "New Product Name"
            )
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
        Assert.Empty(_productRepository.GetAll());
    }



    [Fact]
    public void RenameProduct_WithInvalidName_ShouldThrowArgumentException()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        _productRepository.Add(product);

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _productService.RenameProduct(
                product.Id,
                "  "
            )
        );

        // Assert
        Assert.Equal("name", exception.ParamName);

        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);
        Assert.Equal("Industrial Pump", savedProduct.Name);
    }



    // Deactivate Product tests


    [Fact]
    public void DeactivateProduct_WithActiveProduct_ShouldDeactivateProduct()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        _productRepository.Add(product);

        // Act
        _productService.DeactivateProduct(product.Id);

        // Assert
        Product? result = _productRepository.GetById(product.Id);

        Assert.NotNull(result);
        Assert.False(result.IsActive);

        Assert.Empty(_productRepository.GetActiveProducts());
        Assert.Single(_productRepository.GetAll());
    }




    [Fact]
    public void DeactivateProduct_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _productService.DeactivateProduct(productId)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }


    [Fact]
    public void DeactivateProduct_WithEmptyId_ShouldThrowArgumentException()
    {
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _productService.DeactivateProduct(Guid.Empty)
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }



    [Fact]
    public void DeactivateProduct_WithAlreadyInactiveProduct_ShouldRemainInactive()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        product.Deactivate();

        _productRepository.Add(product);

        // Act
        _productService.DeactivateProduct(product.Id);

        // Assert
        Product? result = _productRepository.GetById(product.Id);

        Assert.NotNull(result);
        Assert.False(result.IsActive);
        Assert.Single(_productRepository.GetAll());
    }


    // Activate Product tests

    [Fact]
    public void ActivateProduct_WithInactiveProduct_ShouldActivateProduct()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        product.Deactivate();

        _productRepository.Add(product);

        // Act
        _productService.ActivateProduct(product.Id);

        // Assert
        Product? result = _productRepository.GetById(product.Id);

        Assert.NotNull(result);
        Assert.True(result.IsActive);

        Assert.Single(_productRepository.GetActiveProducts());
    }


    [Fact]
    public void ActivateProduct_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _productService.ActivateProduct(productId)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }



    [Fact]
    public void ActivateProduct_WithEmptyId_ShouldThrowArgumentException()
    {
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _productService.ActivateProduct(Guid.Empty)
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }



    [Fact]
    public void ActivateProduct_WithAlreadyActiveProduct_ShouldRemainActive()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );

        _productRepository.Add(product);

        // Act
        _productService.ActivateProduct(product.Id);

        // Assert
        Product? result = _productRepository.GetById(product.Id);

        Assert.NotNull(result);
        Assert.True(result.IsActive);
        Assert.Single(_productRepository.GetActiveProducts());
        Assert.Single(_productRepository.GetAll());
    }


    // Update Description

    [Fact]
    public void UpdateProductDescription_WithValidDescription_ShouldUpdateDescription()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece,
            "Old description"
        );

        _productRepository.Add(product);

        // Act
        _productService.UpdateProductDescription(
            product.Id,
            "Heavy duty industrial water pump"
        );

        // Assert
        Product? updatedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(updatedProduct);
        Assert.Equal(
            "Heavy duty industrial water pump",
            updatedProduct.Description
        );

        Assert.Equal(product.Id, updatedProduct.Id);
        Assert.Equal("PUMP-001", updatedProduct.Sku);
    }


    [Fact]
    public void UpdateProductDescription_WithNullDescription_ShouldClearDescription()
    {
        // Arrange
        Product product = new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece,
            "Old description"
        );

        _productRepository.Add(product);

        // Act
        _productService.UpdateProductDescription(
            product.Id,
            null
        );

        // Assert
        Product? updatedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(updatedProduct);
        Assert.Null(updatedProduct.Description);
    }



    [Fact]
    public void UpdateProductDescription_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _productService.UpdateProductDescription(
                    productId,
                    "New description"
                )
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }



    [Fact]
    public void UpdateProductDescription_WithEmptyId_ShouldThrowArgumentException()
    {
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _productService.UpdateProductDescription(
                Guid.Empty,
                "New description"
            )
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
}
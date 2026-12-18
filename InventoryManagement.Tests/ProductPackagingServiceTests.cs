using InventoryManagement.Application.DTOs.ProductPackagings;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Xunit;

namespace InventoryManagement.Tests;

public class ProductPackagingServiceTests
{
    private readonly InMemoryProductRepository _productRepository;
    private readonly ProductPackagingService _service;

    public ProductPackagingServiceTests()
    {
        _productRepository = new InMemoryProductRepository();

        _service = new ProductPackagingService(
            _productRepository
        );
    }

    private static Product CreateProduct()
    {
        return new Product(
            "PUMP-001",
            "Industrial Pump",
            Guid.NewGuid(),
            BaseUnit.Piece
        );
    }

    [Fact]
    public void AddPackaging_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => _service.AddPackaging(null!)
            );

        // Assert
        Assert.Equal("request", exception.ParamName);
    }

    [Fact]
    public void AddPackaging_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        AddPackagingRequest request = new AddPackagingRequest(
            Guid.Empty,
            "Carton",
            10
        );

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _service.AddPackaging(request)
        );

        // Assert
        Assert.Equal("ProductId", exception.ParamName);
    }

    [Fact]
    public void AddPackaging_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        AddPackagingRequest request = new AddPackagingRequest(
            productId,
            "Carton",
            10
        );

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _service.AddPackaging(request)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }

    [Fact]
    public void AddPackaging_WithValidData_ShouldPersistPackagingAndReturnResult()
    {
        // Arrange
        Product product = CreateProduct();

        _productRepository.Add(product);

        AddPackagingRequest request = new AddPackagingRequest(
            product.Id,
            "Carton",
            10
        );

        // Act
        AddPackagingResult result =
            _service.AddPackaging(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.PackagingId);
        Assert.Equal(product.Id, result.ProductId);
        Assert.Equal("Carton", result.Name);
        Assert.Equal(10, result.BaseUnitQuantity);

        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);

        ProductPackaging actual =
            Assert.Single(savedProduct.Packagings);

        Assert.Equal(result.PackagingId, actual.Id);
        Assert.Equal("Carton", actual.Name);
        Assert.Equal(10, actual.BaseUnitQuantity);
        Assert.True(actual.IsActive);
    }
    // Rename packaging
    [Fact]
    public void RenamePackaging_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => _service.RenamePackaging(null!)
            );

        // Assert
        Assert.Equal("request", exception.ParamName);
    }
    [Fact]
    public void RenamePackaging_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        RenamePackagingRequest request = new RenamePackagingRequest(
            Guid.Empty,
            Guid.NewGuid(),
            "Large Carton"
        );

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _service.RenamePackaging(request)
        );

        // Assert
        Assert.Equal("ProductId", exception.ParamName);
    }
    [Fact]
    public void RenamePackaging_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        RenamePackagingRequest request = new RenamePackagingRequest(
            productId,
            Guid.NewGuid(),
            "Large Carton"
        );

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _service.RenamePackaging(request)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }
    
    
    
    [Fact]
    public void RenamePackaging_WithNonExistingPackaging_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging existingPackaging =
            product.AddPackaging("Carton", 10);

        _productRepository.Add(product);

        Guid nonExistingPackagingId = Guid.NewGuid();

        RenamePackagingRequest request = new RenamePackagingRequest(
            product.Id,
            nonExistingPackagingId,
            "Large Carton"
        );

        // Act
        Assert.Throws<KeyNotFoundException>(
            () => _service.RenamePackaging(request)
        );

        // Assert
        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);

        ProductPackaging actual = Assert.Single(savedProduct.Packagings);

        Assert.Equal(existingPackaging.Id, actual.Id);
        Assert.Equal("Carton", actual.Name);
        Assert.True(actual.IsActive);
    }
    
    
    
    [Fact]
    public void RenamePackaging_WithValidData_ShouldUpdatePackagingAndReturnResult()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        _productRepository.Add(product);

        RenamePackagingRequest request = new RenamePackagingRequest(
            product.Id,
            packaging.Id,
            "Large Carton"
        );

        // Act
        RenamePackagingResult result =
            _service.RenamePackaging(request);

        // Assert
        Assert.Equal(product.Id, result.ProductId);
        Assert.Equal(packaging.Id, result.PackagingId);
        Assert.Equal("Large Carton", result.Name);
        Assert.Equal(10, result.BaseUnitQuantity);
        Assert.True(result.IsActive);

        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);

        ProductPackaging actual = Assert.Single(savedProduct.Packagings);

        Assert.Equal("Large Carton", actual.Name);
        Assert.Equal(packaging.Id, actual.Id);
    }
    
    // Deactivate packaging
    
    [Fact]
    public void DeactivatePackaging_WithExistingProductAndPackaging_ShouldDeactivatePackaging()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        _productRepository.Add(product);

        // Act
        _service.DeactivatePackaging(product.Id, packaging.Id);

        // Assert
        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);

        ProductPackaging actual =
            Assert.Single(savedProduct.Packagings);

        Assert.Equal(packaging.Id, actual.Id);
        Assert.False(actual.IsActive);
    }
    
    
    [Fact]
    public void DeactivatePackaging_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();
        Guid packagingId = Guid.NewGuid();

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _service.DeactivatePackaging(productId, packagingId)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }
    
    
    
    [Fact]
    public void DeactivatePackaging_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _service.DeactivatePackaging(Guid.Empty, Guid.NewGuid())
        );

        // Assert
        Assert.Equal("productId", exception.ParamName);
    }
    
    
    
    [Fact]
    public void DeactivatePackaging_WhenProductIsInactive_ShouldAllowDeactivation()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging packaging =
            product.AddPackaging("Carton", 10);

        product.Deactivate();

        _productRepository.Add(product);

        // Act
        _service.DeactivatePackaging(product.Id, packaging.Id);

        // Assert
        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);

        Assert.False(savedProduct.IsActive);

        ProductPackaging actual =
            Assert.Single(savedProduct.Packagings);

        Assert.False(actual.IsActive);
    }
    
    
    // Replace packaging tests
    
    [Fact]
    public void ReplacePackaging_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(
                () => _service.ReplacePackaging(null!)
            );

        // Assert
        Assert.Equal("request", exception.ParamName);
    }
    
    
    
    [Fact]
    public void ReplacePackaging_WithEmptyProductId_ShouldThrowArgumentException()
    {
        // Arrange
        ReplacePackagingRequest request = new ReplacePackagingRequest(
            Guid.Empty,
            Guid.NewGuid(),
            "Large Carton",
            12
        );

        // Act
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => _service.ReplacePackaging(request)
        );

        // Assert
        Assert.Equal("ProductId", exception.ParamName);
    }
    
    
    
    
    [Fact]
    public void ReplacePackaging_WithNonExistingProduct_ShouldThrowProductNotFoundException()
    {
        // Arrange
        Guid productId = Guid.NewGuid();

        ReplacePackagingRequest request = new ReplacePackagingRequest(
            productId,
            Guid.NewGuid(),
            "Large Carton",
            12
        );

        // Act
        ProductNotFoundException exception =
            Assert.Throws<ProductNotFoundException>(
                () => _service.ReplacePackaging(request)
            );

        // Assert
        Assert.Equal(productId, exception.ProductId);
        Assert.Empty(_productRepository.GetAll());
    }
    
    
    
    
    [Fact]
    public void ReplacePackaging_WithValidData_ShouldReplacePackagingAndReturnResult()
    {
        // Arrange
        Product product = CreateProduct();

        ProductPackaging oldPackaging =
            product.AddPackaging("Carton", 10);

        _productRepository.Add(product);

        ReplacePackagingRequest request = new ReplacePackagingRequest(
            product.Id,
            oldPackaging.Id,
            "Large Carton",
            12
        );

        // Act
        ReplacePackagingResult result =
            _service.ReplacePackaging(request);

        // Assert
        Assert.Equal(product.Id, result.ProductId);
        Assert.Equal(oldPackaging.Id, result.OldPackagingId);
        Assert.NotEqual(oldPackaging.Id, result.NewPackagingId);
        Assert.Equal("Large Carton", result.Name);
        Assert.Equal(12, result.BaseUnitQuantity);

        Product? savedProduct =
            _productRepository.GetById(product.Id);

        Assert.NotNull(savedProduct);
        Assert.Equal(2, savedProduct.Packagings.Count);

        Assert.Contains(
            savedProduct.Packagings,
            p => p.Id == oldPackaging.Id &&
                 p.Name == "Carton" &&
                 p.BaseUnitQuantity == 10 &&
                 !p.IsActive
        );

        Assert.Contains(
            savedProduct.Packagings,
            p => p.Id == result.NewPackagingId &&
                 p.Name == "Large Carton" &&
                 p.BaseUnitQuantity == 12 &&
                 p.IsActive
        );
    }
    
}
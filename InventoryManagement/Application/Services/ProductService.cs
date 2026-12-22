using InventoryManagement.Application.DTOs.Products;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IInventoryRepository _inventoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IInventoryRepository inventoryRepository)
    {
        _productRepository = productRepository
                             ?? throw new ArgumentNullException(nameof(productRepository));

        _categoryRepository = categoryRepository
                              ?? throw new ArgumentNullException(nameof(categoryRepository));

        _inventoryRepository = inventoryRepository
                               ?? throw new ArgumentNullException(nameof(inventoryRepository));
    }


    public CreateProductResult CreateProduct(CreateProductRequest request)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Create Product and validate its domain rules.
        Product product = new Product(
            request.Sku,
            request.Name,
            request.CategoryId,
            request.BaseUnit,
            request.Description
        );

        // Check whether the category exists.
        Category? category = _categoryRepository.GetById(product.CategoryId);

        if (category is null)
        {
            throw new CategoryNotFoundException(product.CategoryId);
        }

        // Check whether the category is active.
        if (!category.IsActive)
        {
            throw new InactiveCategoryException(category.Id);
        }

        // Check SKU uniqueness.
        Product? existingProduct = _productRepository.GetBySku(product.Sku);

        if (existingProduct is not null)
        {
            throw new DuplicateProductSkuException(product.Sku);
        }

        // Create the initial inventory.
        Inventory inventory = new Inventory(product.Id);

        // Save the product.
        _productRepository.Add(product);

        // Save the inventory.
        _inventoryRepository.Add(inventory);

        // Return the creation result.
        return new CreateProductResult(
            product.Id,
            product.Sku,
            product.Name,
            product.CategoryId,
            product.BaseUnit,
            product.Description
        );
    }


    public void RenameProduct(Guid productId, string newName)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }


        // Retrieve Product
        Product? product = _productRepository.GetById(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        // Rename Product
        product.Rename(newName);

        // Persist changes
        _productRepository.Update(product);
    }


    public void DeactivateProduct(Guid productId)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        // Deactivate Product
        product.Deactivate();

        // Persist changes
        _productRepository.Update(product);
    }


    public void ActivateProduct(Guid productId)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        // Activate Product
        product.Activate();

        // Persist changes
        _productRepository.Update(product);
    }


    public void UpdateProductDescription(
        Guid productId,
        string? description)
    {
        // Validate Product ID
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(productId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        // Update Description
        product.UpdateDescription(description);

        // Persist changes
        _productRepository.Update(product);
    }
}
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs.ProductPackagings;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public class ProductPackagingService
{
    private readonly IProductRepository _productRepository;

    public ProductPackagingService(
        IProductRepository productRepository)
    {
        _productRepository = productRepository
                             ?? throw new ArgumentNullException(nameof(productRepository));
    }
    
    
    
    public AddPackagingResult AddPackaging(AddPackagingRequest request)
    {
        // Validate Request
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Validate Product ID
        if (request.ProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(request.ProductId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(request.ProductId);

        if (product is null)
        {
            throw new ProductNotFoundException(request.ProductId);
        }

        // Add Packaging
        ProductPackaging packaging = product.AddPackaging(
            request.Name,
            request.BaseUnitQuantity
        );

        // Persist Product
        _productRepository.Update(product);

        // Return Result
        return new AddPackagingResult(
            packaging.Id,
            product.Id,
            packaging.Name,
            packaging.BaseUnitQuantity
        );
    }
    
    
    public RenamePackagingResult RenamePackaging(
        RenamePackagingRequest request)
    {
        // Validate Request
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Validate Product ID
        if (request.ProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(request.ProductId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(request.ProductId);

        if (product is null)
        {
            throw new ProductNotFoundException(request.ProductId);
        }

        // Rename Packaging
        ProductPackaging packaging = product.RenamePackaging(
            request.PackagingId,
            request.NewName
        );

        // Persist Product
        _productRepository.Update(product);

        // Return Result
        return new RenamePackagingResult(
            product.Id,
            packaging.Id,
            packaging.Name,
            packaging.BaseUnitQuantity,
            packaging.IsActive
        );
    }
    
    
    public void DeactivatePackaging(Guid productId, Guid packagingId)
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

        // Deactivate Packaging
        product.DeactivatePackaging(packagingId);

        // Persist Product
        _productRepository.Update(product);
    }
    
    
    
    public ReplacePackagingResult ReplacePackaging(
        ReplacePackagingRequest request)
    {
        // Validate Request
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }
        
        // Validate Product ID
        if (request.ProductId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(request.ProductId)
            );
        }

        // Retrieve Product
        Product? product = _productRepository.GetById(request.ProductId);

        if (product is null)
        {
            throw new ProductNotFoundException(request.ProductId);
        }

        // Replace Packaging
        ProductPackaging newPackaging = product.ReplacePackaging(
            request.OldPackagingId,
            request.NewName,
            request.NewBaseUnitQuantity
        );

        // Persist Product
        _productRepository.Update(product);

        // Return Result
        return new ReplacePackagingResult(
            product.Id,
            request.OldPackagingId,
            newPackaging.Id,
            newPackaging.Name,
            newPackaging.BaseUnitQuantity
        );
    }
}
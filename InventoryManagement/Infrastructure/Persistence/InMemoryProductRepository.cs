using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.Persistence;

public class InMemoryProductRepository : IProductRepository
{
    
    private readonly Dictionary<Guid, Product> _products = new();
    
    public void Add(Product product)
    {
        if (product is null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        bool skuAlreadyExists = _products.Values.Any(existing =>
            string.Equals(
                existing.Sku,
                product.Sku,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (skuAlreadyExists)
        {
            throw new InvalidOperationException(
                $"A product with SKU '{product.Sku}' already exists."
            );
        }

        if (!_products.TryAdd(product.Id, product))
        {
            throw new ArgumentException(
                $"A product with ID '{product.Id}' already exists.",
                nameof(product)
            );
        }
    }

    public void Update(Product product)
    {
        if (product is null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        if (!_products.ContainsKey(product.Id))
        {
            throw new KeyNotFoundException(
                $"Product with ID '{product.Id}' was not found."
            );
        }

        _products[product.Id] = product;
    }

    public Product? GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(id)
            );
        }

        return _products.TryGetValue(id, out Product? product)
            ? product
            : null;
    }

    public Product? GetBySku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException(
                "SKU cannot be null or whitespace.",
                nameof(sku)
            );
        }

        string normalizedSku = sku.Trim();

        return _products.Values.FirstOrDefault(product =>
            string.Equals(
                product.Sku,
                normalizedSku,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    public IReadOnlyCollection<Product> GetAll()
    {
        return _products.Values.ToList();
    }

    public IReadOnlyCollection<Product> GetByCategoryId(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(categoryId)
            );
        }

        return _products.Values
            .Where(product => product.CategoryId == categoryId)
            .ToList();
    }   

    public IReadOnlyCollection<Product> GetActiveProducts()
    {
        return _products.Values
            .Where(product => product.IsActive)
            .ToList();
    }

    public IReadOnlyCollection<Product> SearchByName(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException(
                "Search term cannot be null or whitespace.",
                nameof(searchTerm)
            );
        }

        string normalizedSearchTerm = searchTerm.Trim();

        return _products.Values
            .Where(product => product.Name.Contains(
                normalizedSearchTerm,
                StringComparison.OrdinalIgnoreCase
            ))
            .ToList();
    }
}
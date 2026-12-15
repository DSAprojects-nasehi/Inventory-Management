using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface IProductRepository
{
    // Create
    void Add(Product product);

    // Update
    void Update(Product product);

    // Queries
    Product? GetById(Guid id);

    Product? GetBySku(string sku);

    IReadOnlyCollection<Product> GetAll();

    IReadOnlyCollection<Product> GetByCategoryId(Guid categoryId);

    IReadOnlyCollection<Product> GetActiveProducts();

    IReadOnlyCollection<Product> SearchByName(string searchTerm);
}
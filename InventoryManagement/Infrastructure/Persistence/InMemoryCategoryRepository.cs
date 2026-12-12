using System.Globalization;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.Persistence;

public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly Dictionary<Guid, Category> _categories = new();


    public void Add(Category category)
    {
        if (category == null)
        {
            throw new ArgumentNullException(nameof(category));
        }

        if (_categories.ContainsKey(category.Id))
        {
            throw new ArgumentException($"Category with id {category.Id} is already registered");
        }
        _categories.Add(category.Id, category);
    }

    public Category? GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID cannot be empty.",
                nameof(id)
            );
        }
        
        return _categories.ContainsKey(id) ? _categories[id] : null;
    }

    public IReadOnlyCollection<Category> GetAll()
    {
        return _categories.Values.ToList();
    }

    public bool ExistsByName(string name, Guid? excludedCategoryId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Category name cannot be empty.",
                nameof(name));
        }
        
        string normalizedName = name.Trim();
        
        return _categories.Values.Any(category => (!excludedCategoryId.HasValue ||
                                                   category.Id != excludedCategoryId) &&
                                                  string.Equals(category.Name, 
                                                      normalizedName, 
                                                      StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Category category)
    {
        if (category == null)
        {
            throw new ArgumentNullException(nameof(category));
        }

        if (!_categories.ContainsKey(category.Id))
        {
            throw new KeyNotFoundException(
                $"Category with id {category.Id} was not found."
            );
        }

        _categories[category.Id] = category;
    }
}
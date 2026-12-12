using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface ICategoryRepository
{
    void Add(Category category);
    
    Category? GetById(Guid id);
    
    IReadOnlyCollection<Category> GetAll();
    
    bool ExistsByName(string name, Guid? excludedCategoryId  = null);
    
    void Update(Category category);
    
}
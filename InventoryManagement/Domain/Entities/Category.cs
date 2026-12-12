namespace InventoryManagement.Domain.Entities;

public class Category : IEquatable<Category>
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    
    public bool IsActive { get; private set; }
    
    public  Category( string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty",  nameof(name));
        }
        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsActive = true;
    }

    public void Activate()
    {
        IsActive = true;
    }
    
    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateDescription(string? newDescription)
    {
        Description = string.IsNullOrWhiteSpace(newDescription) ? null : newDescription.Trim();
    }
    
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("Category name cannot be empty", nameof(newName));
        }
        Name = newName.Trim();
    }

    public bool Equals(Category? other)
    {
        return other is not null && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is Category category && Equals(category);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
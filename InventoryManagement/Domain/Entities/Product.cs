using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class Product : IEquatable<Product>
{
    public Guid Id { get; }
    public string Sku { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Guid CategoryId { get; private set; }
    public BaseUnit BaseUnit { get; }
    public bool IsActive { get; private set; }

    public Product(string sku, string name, Guid categoryId, BaseUnit baseUnit, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("Sku cannot be null or whitespace.", nameof(sku));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw  new ArgumentException("Name cannot be null or whitespace.", nameof(name));
        }

        if (baseUnit == BaseUnit.Unknown || !Enum.IsDefined(baseUnit))
        {
            throw new ArgumentException("BaseUnit cannot be null or default or invalid.", nameof(baseUnit));
        }

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("CategoryId cannot be empty.", nameof(categoryId));
        }
        Id = Guid.NewGuid();
        Sku = sku.Trim();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(); 
        CategoryId = categoryId;
        BaseUnit = baseUnit;
        IsActive = true;
    }
    
    
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
        }
        Name = name.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
    
    public void UpdateDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public bool Equals(Product? other)
    {
        return other is not null && Id == other.Id;
    }
    
    public override bool Equals(object? obj)
    {
        return obj is Product other && Equals(other);
    }
    
    public override int GetHashCode() { return Id.GetHashCode(); }
    
    
}
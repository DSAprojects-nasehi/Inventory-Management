using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class Product : IEquatable<Product>
{
    public Guid Id { get; }
    public string Sku { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Guid CategoryId { get; }
    public BaseUnit BaseUnit { get; }
    public bool IsActive { get; private set; }
    
    // related product packaging
    
    private readonly List<ProductPackaging> _packagings = new();

    public IReadOnlyCollection<ProductPackaging> Packagings => _packagings.AsReadOnly();
    
    //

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


    
    
    // related Product Packaging
    
    public ProductPackaging AddPackaging(
        string name,
        decimal baseUnitQuantity)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "Cannot add packaging to an inactive product."
            );
        }

        ProductPackaging packaging = new ProductPackaging(
            Id,
            name,
            baseUnitQuantity
        );

        bool alreadyExists = _packagings.Any(existing =>
            existing.IsActive &&
            string.Equals(
                existing.Name,
                packaging.Name,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                $"An active packaging with name '{packaging.Name}' already exists."
            );
        }

        _packagings.Add(packaging);

        return packaging;
    }




    public ProductPackaging RenamePackaging(Guid packagingId, string newName)
    {
        if (packagingId == Guid.Empty)
        {
            throw new ArgumentException(
                "Packaging ID cannot be empty.",
                nameof(packagingId));
        }

        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException(
                "Name cannot be null or whitespace.",
                nameof(newName));
        }

        ProductPackaging? packaging = _packagings
            .FirstOrDefault(existing => existing.Id == packagingId);

        if (packaging is null)
        {
            throw new KeyNotFoundException(
                "Packaging was not found.");
        }

        string normalizedName = newName.Trim();

        if (packaging.IsActive)
        {
            bool alreadyExists = _packagings.Any(existing =>
                existing.Id != packagingId &&
                existing.IsActive &&
                string.Equals(
                    existing.Name,
                    normalizedName,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    $"An active packaging with name '{normalizedName}' already exists.");
            }
        }

        packaging.Rename(normalizedName);

        return packaging;
    }

    public void DeactivatePackaging(Guid packagingId)
    {
        if (packagingId == Guid.Empty)
        {
            throw new ArgumentException("Packaging ID cannot be empty", nameof(packagingId));
        }
        
        ProductPackaging? packaging = _packagings
            .FirstOrDefault(p => p.Id == packagingId);

        if (packaging is null)
        {
            throw new KeyNotFoundException(
                "Packaging was not found."
            );
        }

        packaging.Deactivate();
    }


    public ProductPackaging ReplacePackaging(
        Guid oldPackagingId,
        string newName,
        decimal newBaseUnitQuantity)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "Cannot replace packaging of an inactive product."
            );
        }

        if (oldPackagingId == Guid.Empty)
        {
            throw new ArgumentException(
                "Packaging ID cannot be empty.",
                nameof(oldPackagingId)
            );
        }

        ProductPackaging? oldPackaging = _packagings
            .FirstOrDefault(p => p.Id == oldPackagingId);

        if (oldPackaging is null)
        {
            throw new KeyNotFoundException(
                "Packaging was not found."
            );
        }

        if (!oldPackaging.IsActive)
        {
            throw new InvalidOperationException(
                "Cannot replace an inactive packaging."
            );
        }

        // Create the new packaging before changing the old one.
        ProductPackaging newPackaging = new ProductPackaging(
            Id,
            newName,
            newBaseUnitQuantity
        );

        bool alreadyExists = _packagings.Any(existing =>
            existing.Id != oldPackagingId &&
            existing.IsActive &&
            string.Equals(
                existing.Name,
                newPackaging.Name,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                $"An active packaging with name '{newPackaging.Name}' already exists."
            );
        }

        // All validations have passed.
        _packagings.Add(newPackaging);

        oldPackaging.Deactivate();

        return newPackaging;
    }
    
    
    
}
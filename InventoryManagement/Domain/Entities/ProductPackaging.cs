namespace InventoryManagement.Domain.Entities;

public class ProductPackaging
{
    public Guid Id { get; }
    public Guid ProductId { get; }
    public string Name { get; private set; }
    public decimal BaseUnitQuantity { get; }
    public bool IsActive { get; private set; }

    internal ProductPackaging(
        Guid productId,
        string name,
        decimal baseUnitQuantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "ProductId cannot be empty.",
                nameof(productId)
            );
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Packaging name cannot be null or whitespace.",
                nameof(name)
            );
        }

        if (baseUnitQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(baseUnitQuantity),
                "BaseUnitQuantity must be greater than zero."
            );
        }

        Id = Guid.NewGuid();
        ProductId = productId;
        Name = name.Trim();
        BaseUnitQuantity = baseUnitQuantity;
        IsActive = true;
    }
    
    
    
    internal void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException(nameof(newName));
        }

        Name = newName.Trim();
    }

    internal void Deactivate()
    {
        IsActive = false;
    }
}
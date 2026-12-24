namespace InventoryManagement.Application.DTOs.Categories;

public sealed class CreateCategoryRequest
{
    public string Name { get; }
    public string? Description { get; }

    public CreateCategoryRequest(string name, string? description = null)
    {
        Name = name;
        Description = description;
    }
}
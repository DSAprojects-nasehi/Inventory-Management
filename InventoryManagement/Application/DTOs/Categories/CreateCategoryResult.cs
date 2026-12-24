namespace InventoryManagement.Application.DTOs.Categories;

public sealed record CreateCategoryResult(
    Guid CategoryId,
    string Name,
    string? Description,
    bool IsActive);
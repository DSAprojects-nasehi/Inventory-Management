using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.DTOs.Products;

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    Guid CategoryId,
    BaseUnit BaseUnit,
    string? Description = null
);
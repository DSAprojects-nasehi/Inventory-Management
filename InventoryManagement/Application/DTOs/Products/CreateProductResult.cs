namespace InventoryManagement.Application.DTOs.Products;

public sealed record CreateProductResult(Guid ProductId, string Sku, string Name );
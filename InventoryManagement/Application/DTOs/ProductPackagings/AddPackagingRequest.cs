namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record AddPackagingRequest(
    Guid ProductId,
    string Name,
    decimal BaseUnitQuantity
);
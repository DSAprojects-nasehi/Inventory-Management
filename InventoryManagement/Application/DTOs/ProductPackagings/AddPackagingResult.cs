namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record AddPackagingResult(
    Guid PackagingId,
    Guid ProductId,
    string Name,
    decimal BaseUnitQuantity
);
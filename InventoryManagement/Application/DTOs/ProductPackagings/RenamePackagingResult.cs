namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record RenamePackagingResult(
    Guid ProductId,
    Guid PackagingId,
    string Name,
    decimal BaseUnitQuantity,
    bool IsActive
);
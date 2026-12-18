namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record ReplacePackagingResult(
    Guid ProductId,
    Guid OldPackagingId,
    Guid NewPackagingId,
    string Name,
    decimal BaseUnitQuantity
);
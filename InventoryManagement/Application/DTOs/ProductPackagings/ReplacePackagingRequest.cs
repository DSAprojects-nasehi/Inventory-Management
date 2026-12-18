namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record ReplacePackagingRequest(
    Guid ProductId,
    Guid OldPackagingId,
    string NewName,
    decimal NewBaseUnitQuantity
);
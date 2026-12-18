namespace InventoryManagement.Application.DTOs.ProductPackagings;

public sealed record RenamePackagingRequest(
    Guid ProductId,
    Guid PackagingId,
    string NewName
);
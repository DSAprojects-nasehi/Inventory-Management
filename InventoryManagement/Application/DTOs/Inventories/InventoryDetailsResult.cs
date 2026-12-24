using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.DTOs.Inventories;

public sealed record InventoryDetailsResult(
    Guid ProductId,
    decimal QuantityOnHand,
    decimal MinimumStockLevel,
    InventoryStatus Status);
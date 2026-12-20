using System;
using product_management.Domain.Enums;

namespace product_management.Application.DTOs.StockMovement;

public record StockMovementResponse(
    Guid Id,
    Guid ProductId,
    MovementType MovementType,
    decimal Quantity,
    decimal BalanceBefore,
    decimal BalanceAfter,
    string? ReferenceNumber,
    string? Reason,
    DateTime CreatedAt
);

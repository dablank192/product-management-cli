using System;

namespace product_management.Application.DTOs.StockMovement;

public record StockInRequest(
    Guid ProductId,
    decimal Quantity,
    string? ReferenceNumber
);

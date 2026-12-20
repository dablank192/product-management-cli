using System;

namespace product_management.Application.DTOs.StockMovement;

public record StockAdjustmentRequest(
    Guid ProductId,
    decimal ActualQuantity,
    string Reason
);

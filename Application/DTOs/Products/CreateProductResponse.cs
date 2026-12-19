using System;
using product_management.Domain.Enums;

namespace product_management.Application.DTOs.Products;

public record CreateProductResponse(
    Guid Id,
    string Name,
    string? Description,
    string Sku,
    string? Unit,
    decimal MinimumStockLevel,
    decimal Stock,
    bool IsActive,
    StockStatus StockStatus,
    Guid? CategoryId,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

using System;

namespace product_management.Application.DTOs.Products;

public record ProductRequest(
    string Name,
    string Sku,
    string? Description,
    string Unit,
    int MinimumStockLevel,
    Guid? CategoryId
);

using System;

namespace product_management.Application.DTOs.Products;

public record CreateProductRequest(
    string Name,
    string Sku,
    string? Description,
    string Unit,
    int MinimumStockLevel,
    Guid? CategoryId
);

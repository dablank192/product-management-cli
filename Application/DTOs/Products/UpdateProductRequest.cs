using System;

namespace product_management.Application.DTOs.Products;

public record UpdateProductRequest(
    Guid Id,
    string Name,
    string? Description,
    Guid? CategoryId,
    decimal MinimumStockLevel
);
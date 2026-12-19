using System;
using product_management.Application.DTOs.Products;
using product_management.Domain.Entities;

namespace product_management.Application.Mappers;

public static class ProductMapper
{
    public static ProductResponse ToProduct(Product product)
    {
        var response = new ProductResponse(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            Sku: product.SKU,
            Unit: product.Unit,
            MinimumStockLevel: product.MinimumStockLevel,
            Stock: product.CurrentStock,
            IsActive: product.IsActive,
            StockStatus: product.GetStockStatus(),
            CategoryId: product.CategoryId,
            CreatedAt: product.CreatedAt,
            UpdatedAt: product.UpdatedAt
        );

        return response;
    }
}

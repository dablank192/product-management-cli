using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;
using product_management.Application.Mappers;

namespace product_management.Application.UseCases.Products;

public class GetProductBySku(
    IProductRepository prodRepo
)
{
    public async Task<ProductResponse> ExecuteAsync(string sku, CancellationToken ct = default)
    {
        if(string.IsNullOrEmpty(sku)) throw new ArgumentException(
            message: "Product's SKU must not be null or empty"
        );

        string validSKU = sku.Trim().ToUpper();

        var product = await prodRepo.GetProductBySkuAsync(validSKU)
        ?? throw new ArgumentException(
            message: "Invalid SKU or product not existed"
        );

        return ProductMapper.ToProduct(product);
    }
}

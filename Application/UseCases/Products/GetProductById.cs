using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;
using product_management.Application.Mappers;

namespace product_management.Application.UseCases.Products;

public class GetProductById(
    IProductRepository prodRepo
)
{
    public async Task<ProductResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        if(id == Guid.Empty) throw new ArgumentException(
            message: "Invalid product Id"
        );
        
        var product = await prodRepo.GetProductByIdAsync(id, ct)
        ?? throw new ArgumentException(
            message: "Product not existed or not found"
        );

        return ProductMapper.ToProduct(product);
    }
}

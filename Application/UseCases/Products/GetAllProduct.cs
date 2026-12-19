using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;
using product_management.Application.Mappers;

namespace product_management.Application.UseCases.Products;

public class GetAllProduct(
    IProductRepository prodRepo
)
{
    public async Task<List<ProductResponse>> ExecuteAsync(CancellationToken ct = default)
    {
        var products = await prodRepo.GetAllProductAsync(ct);

        var listedProd = products
        .Select(t => ProductMapper.ToProduct(t))
        .ToList();

        return listedProd;
    }
}

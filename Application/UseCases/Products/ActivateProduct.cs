using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;

namespace product_management.Application.UseCases.Products;

public class ActivateProduct(
    IProductRepository prodRepo,
    IUnitOfWork dbContext
)
{
    public async Task<bool> ExecuteAsync(Guid prodId, CancellationToken ct = default)
    {
        if(prodId == Guid.Empty) throw new ArgumentException(
            message: "Invalid Product Id"
        );

        var product = await prodRepo.GetProductByIdAsync(prodId, ct)
        ?? throw new ArgumentException(
            message: "Product not found or not existed"
        );

        product.ActivateProduct();
        await dbContext.SaveChangesAsync(ct);

        return true;
    }
}

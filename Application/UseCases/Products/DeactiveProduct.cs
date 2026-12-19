using System;
using product_management.Application.Interface;

namespace product_management.Application.UseCases.Products;

public class DeactiveProduct(
    IProductRepository prodRepo,
    IUnitOfWork dbContext
)
{
    public async Task<bool> ExecuteAsyn(Guid prodId, CancellationToken ct = default)
    {
        if(prodId == Guid.Empty) throw new ArgumentException(
            message: "Invalid Product Id"
        );

        var product = await prodRepo.GetProductByIdAsync(prodId, ct)
        ?? throw new ArgumentException(
            message: "Product not found or not existed"
        );

        product.DeactivateProduct();
        await dbContext.SaveChangesAsync(ct);

        return true;
    }
}

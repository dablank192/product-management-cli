using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;
using product_management.Application.Mappers;
using product_management.Domain.Entities;

namespace product_management.Application.UseCases.Products;

public class UpdateProduct(
    IProductRepository prodRepo,
    ICategoryRepository ctgRepo,
    IUnitOfWork dbContext
)
{
    public async Task<ProductResponse> ExecuteAsync(UpdateProductRequest req, CancellationToken ct = default)
    {
        var product = await prodRepo.GetProductByIdAsync(req.Id, ct)
        ?? throw new ArgumentException(
            message: "Product's Id is invalid or product not existed"
        );

        if(req.CategoryId is Guid categoryId)
        {
            var category = await ctgRepo.GetCategoryByIdAsync(categoryId, ct);
            if(category == null) throw new ArgumentException(
                message: "Category invalid or not existed"
            );
            
        }

        product.UpdateInformation(
            name: req.Name,
            description: req.Description,
            categoryId: req.CategoryId,
            minStockLvl: req.MinimumStockLevel
        );

        await dbContext.SaveChangesAsync(ct);

        return ProductMapper.ToProduct(product);
    }
}

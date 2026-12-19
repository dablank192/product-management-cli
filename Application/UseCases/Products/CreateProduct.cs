using System;
using product_management.Application.DTOs.Products;
using product_management.Application.Interface;
using product_management.Domain.Entities;

namespace product_management.Application.UseCases.Products;

public class CreateProduct(
    IProductRepository prodRepo,
    IUnitOfWork dbContext,
    ICategoryRepository ctgRepo
)
{
    public async Task<CreateProductResponse> ExecuteAsync(
        CreateProductRequest req,
        CancellationToken ct = default
    )
    {
        var newProduct = new Product(
            name: req.Name,
            sku: req.Sku,
            unit: req.Unit,
            minimumStockLevel: req.MinimumStockLevel,
            categoryId: req.CategoryId,
            description: req.Description
        );

        var isDuplicateProd = await prodRepo.IsExistedBySkuAsync(sku: newProduct.SKU);

        if(isDuplicateProd) throw new ArgumentException(
            message: "Product's SKU is already existed"
        );

        if(newProduct.CategoryId is Guid categoryId)
        {
            var category = await ctgRepo.GetCategoryByIdAsync(id: categoryId);
            if(category == null) throw new ArgumentException(
                message: "Category is invalid or not existed"
            );
        };

        await prodRepo.AddProductAsync(product: newProduct);
        await dbContext.SaveChangesAsync(ct);

        var response = new CreateProductResponse(
            Id: newProduct.Id,
            Name: newProduct.Name,
            Description: newProduct.Description,
            Sku: newProduct.SKU,
            Unit: newProduct.Unit,
            MinimumStockLevel: newProduct.MinimumStockLevel,
            Stock: newProduct.CurrentStock,
            IsActive: newProduct.IsActive,
            StockStatus: newProduct.GetStockStatus(),
            CategoryId: newProduct.CategoryId,
            CreatedAt: newProduct.CreatedAt,
            UpdatedAt: newProduct.UpdatedAt
        );

        return response;
    }
}

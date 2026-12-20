using System;
using product_management.Application.DTOs.StockMovement;
using product_management.Application.Interface;
using product_management.Application.Mappers;

namespace product_management.Application.UseCases.StockMovement;

public class StockOut(
    IProductRepository prodRepo,
    IStockmovementRepository stkRepo,
    IUnitOfWork dbContext
)
{
    public async Task<StockMovementResponse> ExecuteAsync(StockInRequest req, CancellationToken ct = default)
    {
        if(req.ProductId == Guid.Empty) throw new ArgumentException(
            message: "Product's Id invalid"
        );

        var product = await prodRepo.GetProductByIdAsync(req.ProductId, ct)
        ?? throw new ArgumentException(
            message: "Product Id not found or not existed"
        );

        var stkMovement = product.DecreaseStock(
            quantity: req.Quantity,
            referenceNumber: req.ReferenceNumber
        );

        await stkRepo.AddStkMovementAsync(stkMovement, ct);
        await dbContext.SaveChangesAsync(ct);

        return StockMovementMapper.ToStockMovement(stkMovement);
    }
}

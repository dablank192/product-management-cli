using System;
using product_management.Application.DTOs.StockMovement;
using product_management.Application.Interface;
using product_management.Application.Mappers;

namespace product_management.Application.UseCases.StockMovement;

public class StockAdjustment(
    IProductRepository prodRepo,
    IStockmovementRepository stkRepo,
    IUnitOfWork dbContext
)
{
    public async Task<StockMovementResponse> ExecuteAsync(StockAdjustmentRequest req, CancellationToken ct = default)
    {
        if(req.ProductId == Guid.Empty) throw new ArgumentException(
            message: "Invalid Product Id"
        );
        
        var product = await prodRepo.GetProductByIdAsync(req.ProductId, ct)
        ?? throw new ArgumentException(
            message: "Product's Id invalid"
        );

        var stkAdjust = product.AdjustStock(
            reason: req.Reason,
            actualQuantity: req.ActualQuantity
        );

        if(stkAdjust == null) return null;
        else if(stkAdjust != null)
        {
            await stkRepo.AddStkMovementAsync(stkAdjust, ct);
            await dbContext.SaveChangesAsync(ct);
        }

        return StockMovementMapper.ToStockMovement(stkAdjust);
    }
}

using System;
using product_management.Application.DTOs.StockMovement;
using product_management.Domain.Entities;

namespace product_management.Application.Mappers;

public static class StockMovementMapper
{
    public static StockMovementResponse ToStockMovement(StockMovement stockMovement)
    {
        var response = new StockMovementResponse(
            Id: stockMovement.Id,
            ProductId: stockMovement.ProductId,
            MovementType: stockMovement.MovementType,
            Quantity: stockMovement.Quantity,
            BalanceBefore: stockMovement.BalanceBefore,
            BalanceAfter: stockMovement.BalanceAfter,
            ReferenceNumber: stockMovement.ReferenceNumber,
            Reason: stockMovement.Reason,
            CreatedAt: stockMovement.CreatedAt
        );

        return response;
    }
}

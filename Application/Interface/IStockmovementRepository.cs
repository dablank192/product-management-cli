using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface IStockmovementRepository
{
    public Task<StockMovement?> GetStkMovementByIdAsync(Guid id);
    public Task<StockMovement?> GetStkMovementByPrdIdAsync(Guid id);
    public Task<IReadOnlyList<StockMovement>> GetAllStkMovementAsync();
    public Task AddStkMovementAsync(StockMovement stockMovement);
}

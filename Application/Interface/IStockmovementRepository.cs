using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface IStockmovementRepository
{
    public Task<StockMovement?> GetStkMovementByIdAsync(Guid id, CancellationToken ct = default);
    public Task<StockMovement?> GetStkMovementByPrdIdAsync(Guid id, CancellationToken ct = default);
    public Task<IReadOnlyList<StockMovement>> GetAllStkMovementAsync(CancellationToken ct = default);
    public Task AddStkMovementAsync(StockMovement stockMovement, CancellationToken ct = default);
}

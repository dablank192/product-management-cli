using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface IProductRepository
{
    public Task<Product?> GetProductByIdAsync(Guid id, CancellationToken ct = default);
    public Task<Product?> GetProductBySkuAsync(string sku, CancellationToken ct = default);
    public Task<IReadOnlyList<Product>> GetAllProductAsync(CancellationToken ct = default);
    public Task<bool> IsExistedBySkuAsync(string sku, CancellationToken ct = default);
    public Task AddProductAsync(Product product, CancellationToken ct = default);
}

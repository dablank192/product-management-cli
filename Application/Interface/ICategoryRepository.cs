using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface ICategoryRepository
{
    public Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken ct = default);
    public Task<Category?> GetCategoryByNameAsync(string name, CancellationToken ct = default);
    public Task<IReadOnlyList<Category>> GetAllCategoryAsync(CancellationToken ct = default);
    public Task<bool> ExistedByNameAsync(string name, CancellationToken ct = default);
    public Task AddAsync(Category category, CancellationToken ct = default);
}

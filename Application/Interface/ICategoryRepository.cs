using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface ICategoryRepository
{
    public Task<Category?> GetCategoryByIdAsync(Guid id);
    public Task<Category?> GetCategoryByNameAsync(string name);
    public Task<IReadOnlyList<Category>> GetAllCategoryAsync();
    public Task<bool> ExistedByNameAsync(string name);
    public Task AddAsync(Category category);
}

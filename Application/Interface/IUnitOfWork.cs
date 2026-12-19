using System;
using product_management.Domain.Entities;

namespace product_management.Application.Interface;

public interface IUnitOfWork
{
    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default
    );
}

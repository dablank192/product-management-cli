using System;

namespace product_management.Domain.Entities;

public class Category
{
    private readonly Guid Id;
    public required string Name {get; set;}
    public required string Description {get; set;}
}

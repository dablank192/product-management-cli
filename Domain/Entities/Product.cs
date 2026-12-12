using System;

namespace product_management.Domain.Entities;

public class Product
{
    private readonly Guid Id;
    public Guid SKU {get;}
    public required string Name {get; set;}
    public string? Description {get; set;}
    public Guid? CategoryId {get; set;}
    public string? Unit {get; set;}
    public int MinimumStockLevel {get; set;}
    public int CurrentStock {get; set;}
    public bool IsActive {get; set;} = true;
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public DateTime UpdatedAt {get; set;} = DateTime.Now;
}

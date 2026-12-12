using System;
using product_management.Domain.Enums;

namespace product_management.Domain.Entities;

public class StockMovement
{
    private readonly Guid Id;
    public Guid ProductId {get; set;}
    public MovementType MovementType {get; set;}
    public int Quantity {get; set;}
    public int BalanceBefore {get; set;}
    public int BalanceAfter {get; set;}
    public string? Reason {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.Now;
}

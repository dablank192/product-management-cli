using System;

namespace product_management.Domain.Entities;

public class LeaveType
{
    private readonly Guid Id;
    public required string Name {get; set;}
    public bool IsDeductible {get; set;} = true;
}

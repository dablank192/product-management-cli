using System;
using product_management.Domain.Entities.Enums;

namespace product_management.Domain.Entities;

public class Employee
{
    private readonly Guid Id;
    public Guid EmployeeCode {get;}
    public required string FullName {get; set;}
    public required EmployeeRoles Role {get; set;}
    public Guid ManagerId {get;}
}

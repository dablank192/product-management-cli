using System;

namespace product_management.Domain.Entities;

public class Category
{
    private readonly Guid Id = Guid.NewGuid();
    public string Name {get; set;}
    public string? Description {get; set;}

    public Category(string name, string description)
    {
        ValidateName(name);
        
        Name = name;
        Description = description;
    }

    #region Domain validation
    private static void ValidateName(string name)
    {
        if(string.IsNullOrEmpty(name)) throw new ArgumentException(
            message: "Category Name must not be empty"
        );
    }

    #endregion



    #region Domain method

    public void UpdateInformation(string name, string? description)
    {
        ValidateName(name);
        
        Name = name;
        Description = description;
    }

    #endregion
}

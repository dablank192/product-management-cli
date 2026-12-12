using System;
using Microsoft.Extensions.Options;
using Spectre.Console;

namespace product_management.Domain.Entities;

public class Product
{
    private readonly Guid Id = Guid.NewGuid();
    public required string SKU {get; set;}
    public required string Name {get; set;}
    public string? Description {get; set;} = null;
    public Guid? CategoryId {get; set;} = null;
    public string? Unit {get; set;}
    public decimal MinimumStockLevel {get; set;}
    public decimal CurrentStock {get; set;} = 0;
    public bool IsActive {get; set;} = true;
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public DateTime? UpdatedAt {get; set;} = null;

    public Product(string name, string sku, string unit, int minimumStockLevel)
    {
        ValidateMinimumStockLvl(minimumStockLevel);

        Name = ValidatePrdName(name);
        SKU = ValidateSKU(sku);
        Unit = ValidateUnit(unit);
        MinimumStockLevel = minimumStockLevel;
    }


    #region Domain's business validation
    private static string ValidatePrdName(string prdName)
    {
        if(string.IsNullOrEmpty(prdName)) throw new ArgumentException(
            message: "Product name must not be null or empty"
        );

        string validPrdName = prdName.Trim();

        return validPrdName;
    }

    private static string ValidateSKU(string prdSKU)
    {
        if(string.IsNullOrEmpty(prdSKU)) throw new ArgumentException(
            message: "Product's SKU must not be null or empty"
        );

        string validSKU = prdSKU.Trim().ToUpper();

        return validSKU;
    }

    private static string ValidateUnit(string prdUnit)
    {
        if(string.IsNullOrEmpty(prdUnit)) throw new ArgumentException(
            message: "Product's unit must not be null or empty"
        );

        string validPrdUnit = prdUnit.Trim();

        return validPrdUnit;
    }

    private static void ValidateMinimumStockLvl(decimal prdStockLvl)
    {
        if (prdStockLvl < 0) throw new ArgumentException(
            message: "Minimum Stock level must be 0 or above"
        );
    }

    private void ValidateStatus()
    {
        
        if(IsActive == false) throw new ArgumentException(
            message: "Product's status must be active"
        );
    }

    private static void ValidateQuantity(decimal quantity)
    {
        if(quantity < 0) throw new ArgumentException("Minimum quantity must be 0 or above");

        if(decimal.Round(quantity, 3) != quantity) throw new ArgumentException(
            message: "Product quantity must have at most 3 decimal places."
        );
    }

    private void EnsureSufficientStock(decimal quantity)
    {
        if(quantity > CurrentStock) throw new ArgumentException(
            message: "Insufficient stock"
        );

    }

    #endregion



    #region Domain's method
    public void UpdateInformation( //Update product info
        string name,
        string description,
        Guid? categoryId,
        decimal minStockLvl
    )
    {
        var validatedName = ValidatePrdName(name);
        ValidateMinimumStockLvl(minStockLvl);

        Name = validatedName;
        Description = description;
        CategoryId = categoryId;
        MinimumStockLevel = minStockLvl;

        UpdatedAt = DateTime.Now;
    }

    public void IncreaseStock(decimal quantity) //increase prod stock
    {
        ValidateStatus();
        ValidateQuantity(quantity);

        CurrentStock += quantity;

        UpdatedAt = DateTime.Now;
    }
    
    public void DecreaseStock(decimal quantity)
    {
        ValidateStatus();
        ValidateQuantity(quantity);
        EnsureSufficientStock(quantity);

        CurrentStock -= quantity;

        UpdatedAt = DateTime.Now;
    }

}
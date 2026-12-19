using System;
using Microsoft.Extensions.Options;
using product_management.Domain.Enums;
using Spectre.Console;

namespace product_management.Domain.Entities;

public class Product
{
    public Guid Id {get;} = Guid.NewGuid();
    public string SKU {get; set;}
    public string Name {get; set;}
    public string? Description {get; set;} = null;
    public Guid? CategoryId {get; set;} = null;
    public string? Unit {get; set;}
    public decimal MinimumStockLevel {get; set;}
    public decimal CurrentStock {get; set;} = 0;
    public bool IsActive {get; set;} = true;
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public DateTime? UpdatedAt {get; set;} = null;

    public Product(string name, string sku, string unit, int minimumStockLevel, string? description, Guid? categoryId = null)
    {
        ValidateMinimumStockLvl(minimumStockLevel);
        ValidateCategoryId(categoryId);

        Name = ValidatePrdName(name);
        SKU = ValidateSKU(sku);
        Unit = ValidateUnit(unit);
        MinimumStockLevel = minimumStockLevel;
        CategoryId = categoryId;
        Description = description;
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
        if(quantity <= 0) throw new ArgumentException("Minimum quantity must be 0 or above");

        if(decimal.Round(quantity, 3) != quantity) throw new ArgumentException(
            message: "Product quantity must have at most 3 decimal places."
        );
    }

    private static void ValidateActualQuantity(decimal quantity)
    {
        if(quantity < 0) throw new ArgumentException("Minimum quantity must be 0 or above");

        if(decimal.Round(quantity, 3) != quantity) throw new ArgumentException(
            message: "Product's actual quantity must have at most 3 decimal places."
        );
    }

    private void EnsureSufficientStock(decimal quantity)
    {
        if(quantity > CurrentStock) throw new ArgumentException(
            message: "Insufficient stock"
        );

    }

    private static void ValidateCategoryId(Guid? categoryId)
    {
        if(categoryId == Guid.Empty) throw new ArgumentException(
            message: "Category must not be empty"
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

    public StockMovement IncreaseStock(decimal quantity, string? referenceNumber = null) //increase prod stock
    {
        ValidateStatus();
        ValidateQuantity(quantity);

        var movement = new StockMovement(
            productId: Id,
            movementType: MovementType.StockIn,
            quantity: quantity,
            balanceBefore: CurrentStock,
            balanceAfter: CurrentStock + quantity,
            referenceNumber: referenceNumber,
            reason: null
        );

        CurrentStock += quantity;

        UpdatedAt = DateTime.Now;

        return movement;
    }
    
    public StockMovement DecreaseStock(decimal quantity, string? referenceNumber = null)
    {
        ValidateStatus();
        ValidateQuantity(quantity);
        EnsureSufficientStock(quantity);

        var movement = new StockMovement(
            productId: Id,
            movementType: MovementType.StockOut,
            quantity: quantity,
            balanceBefore: CurrentStock,
            balanceAfter: CurrentStock - quantity,
            reason: null,
            referenceNumber: referenceNumber
        );

        CurrentStock -= quantity;

        UpdatedAt = DateTime.Now;

        return movement;
    }

    public StockMovement? AdjustStock(string reason, decimal actualQuantity)
    {
        ValidateStatus();
        ValidateActualQuantity(actualQuantity);
        
        var stockDiff = actualQuantity - CurrentStock;

        if(stockDiff > 0)
        {
            var movement = new StockMovement(
                productId: Id,
                movementType: MovementType.AdjustmentIncrease,
                quantity: stockDiff,
                balanceBefore: CurrentStock,
                balanceAfter: CurrentStock + stockDiff,
                reason: reason,
                referenceNumber: null
            );

            CurrentStock = actualQuantity;
            UpdatedAt = DateTime.Now;

            return movement;
        }

        else if(stockDiff < 0)
        {
            var movement = new StockMovement(
                productId: Id,
                movementType: MovementType.AdjustmentDecrease,
                quantity: Math.Abs(stockDiff),
                balanceBefore: CurrentStock,
                balanceAfter: actualQuantity,
                reason: reason,
                referenceNumber: null
            );

            CurrentStock = actualQuantity;
            UpdatedAt = DateTime.Now;

            return movement;
        }

        return null;
    }

    public StockStatus GetStockStatus()
    {
        if(CurrentStock == 0) return StockStatus.OutOfStock;

        if(CurrentStock <= MinimumStockLevel) return StockStatus.LowStock;

        return StockStatus.Instock;

    }

    public void ActivateProduct()
    {
        if(IsActive == false)
        {
            IsActive = true;
            UpdatedAt = DateTime.Now;
            return;
        }

        return;
    }

    public void DeactivateProduct()
    {
        if(IsActive == true && CurrentStock == 0)
        {
            IsActive = false;
            UpdatedAt = DateTime.Now;
            return;
        }

        else if(CurrentStock > 0) throw new ArgumentException(
            message: "Product's current stock must be 0 in order to deactivate"
        );

        return;
    }

    public void ChangeCategory(Guid categoryId)
    {
        ValidateCategoryId(categoryId);

        if(categoryId == CategoryId) return;

        CategoryId = categoryId;
    }

    #endregion


}
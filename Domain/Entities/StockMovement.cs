using System;
using Humanizer;
using product_management.Domain.Enums;

namespace product_management.Domain.Entities;

public class StockMovement
{
    private readonly Guid Id = Guid.NewGuid();
    public Guid ProductId {get; set;}
    public MovementType MovementType {get; set;}
    public decimal Quantity {get; set;}
    public decimal BalanceBefore {get; set;}
    public decimal BalanceAfter {get; set;}
    public string? Reason {get; set;} = null;
    public string? ReferenceNumber {get; set;} = null;
    public DateTime CreatedAt {get; set;} = DateTime.Now;

    public StockMovement(
        Guid productId,
        MovementType movementType,
        decimal quantity,
        decimal balanceBefore,
        decimal balanceAfter,
        string? reason,
        string? referenceNumber
    )
    {
        ValidateProdId(productId);
        ValidateMovementType(movementType);
        ValidateQuantity(quantity);
        ValidateBalance(balanceAfter);
        ValidateBalance(balanceBefore);
        ValidateReason(reason, movementType);
        ValidateRefNumber(referenceNumber);
        ValidateMovement(
            movementType,
            quantity,
            balanceBefore,
            balanceAfter
        );

        ProductId = productId;
        MovementType = movementType;
        Quantity = quantity;
        BalanceBefore = balanceBefore;
        BalanceAfter = balanceAfter;
        Reason = reason;
        ReferenceNumber = referenceNumber;
    }

    #region Domain Validation
    private static void ValidateProdId(Guid prodId)
    {
        if(prodId == Guid.Empty) throw new ArgumentException(
            message: "Product Id must not be empty"
        );
    }

    private static void ValidateMovementType(MovementType type)
    {
        if(Enum.IsDefined<MovementType>(type)) throw new ArgumentException(
            message: "Invalid Movement Type"
        );
    }

    private static void ValidateQuantity(decimal quantity)
    {
        if(quantity < 0) throw new ArgumentException("Minimum quantity must be 0 or above");

        if(decimal.Round(quantity, 3) != quantity) throw new ArgumentException(
            message: "Product quantity must have at most 3 decimal places."
        );
    }

    private static void ValidateBalance(decimal balance)
    {
        if(balance <= 0) throw new ArgumentException(
            message: "balance must not be below 0"
        );
    }

    private static string ValidateRefNumber(string refNumber)
    {
        if(refNumber != null)
        {
            var validNum = refNumber.Trim();
            return validNum;
        }

        return refNumber;
    }

    private string ValidateReason (string? reason, MovementType movementType)
    {
        if(
            (movementType == MovementType.AdjustmentIncrease
            || movementType == MovementType.AdjustmentDecrease)
            && string.IsNullOrEmpty(reason)
        )
        throw new ArgumentException(
            message: "Reason must not be empty"
        );

        return reason;
    }

    private void ValidateMovement(
        MovementType movementType,
        decimal quantity,
        decimal balanceBefore,
        decimal balanceAfter
    )
    {
        if(movementType == MovementType.StockIn)
        {
            var validBalanceBefore = balanceBefore + quantity;

            if(balanceAfter != validBalanceBefore) throw new ArgumentException(
                message: "Invalid Balance After"
            );
        }

        else if(movementType == MovementType.StockOut)
        {
            var validBalanceAfter = balanceBefore - quantity;

            if(balanceAfter != validBalanceAfter) throw new ArgumentException(
                message: "Invalid Balance Before"
            );
        }

        else if(movementType == MovementType.AdjustmentIncrease)
        {
            var validIncrease = balanceBefore + quantity;

            if(balanceAfter != validIncrease) throw new ArgumentException(
                message: "Invalid Increase"
            );

            var validDecrease = balanceBefore - quantity;

            if(balanceAfter != validDecrease) throw new ArgumentException(
                message: "Invalid Decrease"
            );
        }

        else throw new ArgumentException(
            message: "Invalid Movementype"
        );
    }
    
    #endregion
}

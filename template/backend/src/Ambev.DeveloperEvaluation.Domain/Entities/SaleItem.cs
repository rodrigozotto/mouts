using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item included in a sale, detailing product, quantity, pricing, and discount calculations.
/// Follows domain-driven design principles with self-contained business rules for discounting.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets the unique identifier of the associated sale.
    /// </summary>
    public Guid SaleId { get; set; }

    /// <summary>
    /// Gets the unique identifier of the product in the external Product domain.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets the denormalized name or description of the product.
    /// Reference from external domain.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets the quantity of the product sold. Must be between 1 and 20.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Gets the unit price of the product.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the calculated discount amount applied to this item.
    /// </summary>
    public decimal Discount { get; private set; }

    /// <summary>
    /// Gets the final total amount for this item (subtotal - discount).
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this item has been cancelled.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SaleItem"/> class.
    /// Required by EF Core.
    /// </summary>
    protected SaleItem() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SaleItem"/> class with product info, quantity, and price.
    /// </summary>
    /// <param name="productId">The product unique identifier.</param>
    /// <param name="productName">The product denormalized name.</param>
    /// <param name="quantity">The quantity sold. Must not exceed 20.</param>
    /// <param name="unitPrice">The unit price of the product.</param>
    public SaleItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty.", nameof(productId));
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name cannot be empty.", nameof(productName));
        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));

        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        IsCancelled = false;

        SetQuantity(quantity);
    }

    /// <summary>
    /// Performs validation of the sale item entity using the SaleItemValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing:
    /// - IsValid: Indicates whether all validation rules passed
    /// - Errors: Collection of validation errors if any rules failed
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleItemValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    /// <summary>
    /// Sets the quantity sold and recalculates the applied discount and total amount.
    /// </summary>
    /// <param name="quantity">The new quantity. Must be between 1 and 20.</param>
    public void SetQuantity(int quantity)
    {
        if (quantity > 20)
        {
            throw new ArgumentException("It's not possible to sell above 20 identical items.");
        }
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        Quantity = quantity;
        CalculateDiscountAndTotal();
    }

    /// <summary>
    /// Updates the unit price of the item and recalculates discount and totals.
    /// </summary>
    /// <param name="unitPrice">The new unit price.</param>
    public void UpdatePrice(decimal unitPrice)
    {
        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));

        UnitPrice = unitPrice;
        CalculateDiscountAndTotal();
    }

    /// <summary>
    /// Cancels this item, changing its status and setting discount/total amount to zero.
    /// </summary>
    public void Cancel()
    {
        IsCancelled = true;
        CalculateDiscountAndTotal();
    }

    /// <summary>
    /// Calculates the discount and total amount based on business logic rules.
    /// Rule 1: Quantity below 4 -> no discount.
    /// Rule 2: Quantity between 4 and 9 -> 10% discount.
    /// Rule 3: Quantity between 10 and 20 -> 20% discount.
    /// </summary>
    private void CalculateDiscountAndTotal()
    {
        if (IsCancelled)
        {
            Discount = 0;
            TotalAmount = 0;
            return;
        }

        decimal subtotal = UnitPrice * Quantity;

        if (Quantity < 4)
        {
            Discount = 0;
        }
        else if (Quantity >= 4 && Quantity < 10)
        {
            Discount = subtotal * 0.10m;
        }
        else if (Quantity >= 10 && Quantity <= 20)
        {
            Discount = subtotal * 0.20m;
        }

        TotalAmount = subtotal - Discount;
    }
}

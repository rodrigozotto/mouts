using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the <see cref="SaleItem"/> entity class.
/// Tests cover discount calculation rules based on item quantity and validation scenarios.
/// </summary>
public class SaleItemTests
{
    /// <summary>
    /// Tests that the correct discount percentage is calculated and applied to the subtotal based on the item quantity.
    /// Covers tier thresholds: < 4 items (0%), 4-9 items (10%), and 10-20 items (20%).
    /// </summary>
    /// <param name="quantity">The item quantity.</param>
    /// <param name="unitPrice">The unit price of the product.</param>
    /// <param name="expectedDiscount">The expected discount amount.</param>
    [Theory(DisplayName = "Should apply correct discount according to quantity")]
    [InlineData(1, 100.0, 0.0)]
    [InlineData(3, 100.0, 0.0)]
    [InlineData(4, 100.0, 40.0)]
    [InlineData(9, 100.0, 90.0)]
    [InlineData(10, 100.0, 200.0)]
    [InlineData(20, 100.0, 400.0)]
    public void Given_QuantityAndPrice_When_Created_Then_ShouldCalculateExpectedDiscount(int quantity, decimal unitPrice, decimal expectedDiscount)
    {
        var item = new SaleItem(Guid.NewGuid(), "Test Product", quantity, unitPrice);

        Assert.Equal(expectedDiscount, item.Discount);
        Assert.Equal((quantity * unitPrice) - expectedDiscount, item.TotalAmount);
    }

    /// <summary>
    /// Tests that attempting to sell above 20 identical items of a product throws an <see cref="ArgumentException"/>.
    /// </summary>
    [Fact(DisplayName = "Should throw ArgumentException when quantity is above 20")]
    public void Given_QuantityAbove20_When_Created_Then_ShouldThrowArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), "Test Product", 21, 10.0m)
        );

        Assert.Contains("It's not possible to sell above 20 identical items.", exception.Message);
    }

    /// <summary>
    /// Tests that initializing a sale item with zero or negative quantity throws an <see cref="ArgumentException"/>.
    /// </summary>
    /// <param name="quantity">The invalid quantity.</param>
    [Theory(DisplayName = "Should throw ArgumentException when quantity is zero or negative")]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Given_InvalidQuantity_When_Created_Then_ShouldThrowArgumentException(int quantity)
    {
        var exception = Assert.Throws<ArgumentException>(() => 
            new SaleItem(Guid.NewGuid(), "Test Product", quantity, 10.0m)
        );

        Assert.Contains("Quantity must be greater than zero.", exception.Message);
    }

    /// <summary>
    /// Tests that when the quantity is updated, the discount is recalculated according to the business rules.
    /// </summary>
    [Fact(DisplayName = "Should update discount when quantity changes")]
    public void Given_SaleItem_When_QuantityChanges_Then_ShouldRecalculateDiscount()
    {
        var item = new SaleItem(Guid.NewGuid(), "Test Product", 2, 100.0m);
        Assert.Equal(0.0m, item.Discount);

        item.SetQuantity(5);

        Assert.Equal(50.0m, item.Discount);
        Assert.Equal(450.0m, item.TotalAmount);
    }

    /// <summary>
    /// Tests that cancelling a sale item sets its discount and total amount to zero.
    /// </summary>
    [Fact(DisplayName = "Should set discount and total to zero when item is cancelled")]
    public void Given_SaleItem_When_Cancelled_Then_DiscountAndTotalShouldBeZero()
    {
        var item = new SaleItem(Guid.NewGuid(), "Test Product", 5, 100.0m);
        Assert.Equal(50.0m, item.Discount);
        Assert.Equal(450.0m, item.TotalAmount);

        item.Cancel();

        Assert.True(item.IsCancelled);
        Assert.Equal(0.0m, item.Discount);
        Assert.Equal(0.0m, item.TotalAmount);
    }

    /// <summary>
    /// Tests that validation passes when all sale item properties are valid.
    /// </summary>
    [Fact(DisplayName = "Validation should pass for valid sale item data")]
    public void Given_ValidSaleItemData_When_Validated_Then_ShouldReturnValid()
    {
        var item = new SaleItem(Guid.NewGuid(), "Test Product", 5, 10.0m);

        var result = item.Validate();

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}

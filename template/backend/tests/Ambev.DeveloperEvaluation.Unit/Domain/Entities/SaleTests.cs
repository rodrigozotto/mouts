using Ambev.DeveloperEvaluation.Domain.Entities;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the <see cref="Sale"/> aggregate root class.
/// Tests cover item addition, updates, item cancellations, and overall sale cancellation total calculations.
/// </summary>
public class SaleTests
{
    /// <summary>
    /// Tests that the sale's total amount is calculated correctly from active items.
    /// </summary>
    [Fact(DisplayName = "Should correctly calculate total amount of active items")]
    public void Given_SaleWithItems_When_TotalRecalculated_Then_ShouldSumActiveItemsOnly()
    {
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "John Doe", branchId, "Main Branch");

        var prod1 = Guid.NewGuid();
        var prod2 = Guid.NewGuid();

        sale.AddItem(prod1, "Product 1", 2, 100.0m);
        sale.AddItem(prod2, "Product 2", 5, 100.0m);

        Assert.Equal(650.0m, sale.TotalAmount);
    }

    /// <summary>
    /// Tests that cancelled items are excluded when calculating the sale's total amount.
    /// </summary>
    [Fact(DisplayName = "Should ignore cancelled items in total amount calculation")]
    public void Given_SaleWithCancelledItems_When_TotalRecalculated_Then_ShouldExcludeCancelledItems()
    {
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "John Doe", branchId, "Main Branch");

        var prod1 = Guid.NewGuid();
        var prod2 = Guid.NewGuid();

        sale.AddItem(prod1, "Product 1", 2, 100.0m);
        sale.AddItem(prod2, "Product 2", 5, 100.0m);

        sale.CancelItem(prod2);

        Assert.Equal(200.0m, sale.TotalAmount);
        var cancelledItem = sale.Items.First(i => i.ProductId == prod2);
        Assert.True(cancelledItem.IsCancelled);
        Assert.Equal(0.0m, cancelledItem.TotalAmount);
    }

    /// <summary>
    /// Tests that cancelling the entire sale transaction cancels all associated items and sets total amount to zero.
    /// </summary>
    [Fact(DisplayName = "Should cancel all items when sale is cancelled")]
    public void Given_Sale_When_Cancelled_Then_AllItemsShouldBeCancelledAndTotalZero()
    {
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "John Doe", branchId, "Main Branch");

        var prod1 = Guid.NewGuid();
        var prod2 = Guid.NewGuid();

        sale.AddItem(prod1, "Product 1", 2, 100.0m);
        sale.AddItem(prod2, "Product 2", 5, 100.0m);

        sale.Cancel();

        Assert.True(sale.IsCancelled);
        Assert.Equal(0.0m, sale.TotalAmount);
        Assert.All(sale.Items, item => Assert.True(item.IsCancelled));
    }

    /// <summary>
    /// Tests that attempting to add an item to a cancelled sale throws an <see cref="InvalidOperationException"/>.
    /// </summary>
    [Fact(DisplayName = "Should throw exception when adding items to cancelled sale")]
    public void Given_CancelledSale_When_AddItem_Then_ShouldThrowInvalidOperationException()
    {
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "John Doe", branchId, "Main Branch");
        sale.Cancel();

        Assert.Throws<InvalidOperationException>(() =>
            sale.AddItem(Guid.NewGuid(), "Product", 1, 10.0m)
        );
    }

    /// <summary>
    /// Tests that validation passes when all sale properties are valid.
    /// </summary>
    [Fact(DisplayName = "Validation should pass for valid sale data")]
    public void Given_ValidSaleData_When_Validated_Then_ShouldReturnValid()
    {
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var sale = new Sale(customerId, "John Doe", branchId, "Main Branch");
        sale.AddItem(Guid.NewGuid(), "Product 1", 2, 10.0m);

        var result = sale.Validate();

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}

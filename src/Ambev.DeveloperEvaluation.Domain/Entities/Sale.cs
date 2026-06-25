using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale transaction aggregate root in the system.
/// Manages customer details, branch information, and sale items with domain events and total calculations.
/// </summary>
public class Sale : BaseEntity
{
    /// <summary>
    /// Gets the unique user-facing sale identification number.
    /// </summary>
    public string SaleNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the date and time when the sale was completed.
    /// </summary>
    public DateTime SaleDate { get; private set; }

    /// <summary>
    /// Gets the unique identifier of the customer from the external Customer domain.
    /// </summary>
    public Guid CustomerId { get; private set; }

    /// <summary>
    /// Gets the denormalized name of the customer.
    /// Reference from external domain.
    /// </summary>
    public string CustomerName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the unique identifier of the branch where the sale was made.
    /// </summary>
    public Guid BranchId { get; private set; }

    /// <summary>
    /// Gets the denormalized name of the branch.
    /// Reference from external domain.
    /// </summary>
    public string BranchName { get; private set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether this entire sale transaction has been cancelled.
    /// </summary>
    public bool IsCancelled { get; private set; }

    /// <summary>
    /// Gets the total amount of the sale, which is the sum of all non-cancelled item totals.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the date and time when the sale record was created in the system.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Gets the date and time of the last update to the sale transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<SaleItem> _items = new();

    /// <summary>
    /// Gets the read-only collection of products/items included in this sale.
    /// </summary>
    public virtual IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="Sale"/> class.
    /// Required by EF Core.
    /// </summary>
    protected Sale() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Sale"/> class.
    /// </summary>
    /// <param name="customerId">The unique customer identifier.</param>
    /// <param name="customerName">The denormalized customer name.</param>
    /// <param name="branchId">The unique branch identifier.</param>
    /// <param name="branchName">The denormalized branch name.</param>
    /// <param name="saleDate">The date of the sale. Defaults to UtcNow if null.</param>
    public Sale(Guid customerId, string customerName, Guid branchId, string branchName, DateTime? saleDate = null)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));
        if (branchId == Guid.Empty)
            throw new ArgumentException("Branch ID cannot be empty.", nameof(branchId));
        if (string.IsNullOrWhiteSpace(branchName))
            throw new ArgumentException("Branch name cannot be empty.", nameof(branchName));

        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
        SaleDate = saleDate ?? DateTime.UtcNow;
        SaleNumber = GenerateSaleNumber();
        IsCancelled = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Performs validation of the sale entity using the SaleValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing:
    /// - IsValid: Indicates whether all validation rules passed
    /// - Errors: Collection of validation errors if any rules failed
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    /// <summary>
    /// Adds an item to the sale, or updates its quantity if it already exists.
    /// </summary>
    /// <param name="productId">The product unique identifier.</param>
    /// <param name="productName">The product denormalized name.</param>
    /// <param name="quantity">The quantity of the product to add.</param>
    /// <param name="unitPrice">The unit price of the product.</param>
    public void AddItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot add items to a cancelled sale.");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            if (existingItem.IsCancelled)
            {
                _items.Remove(existingItem);
            }
            else
            {
                existingItem.SetQuantity(existingItem.Quantity + quantity);
                RecalculateTotalAmount();
                UpdatedAt = DateTime.UtcNow;
                return;
            }
        }

        var item = new SaleItem(productId, productName, quantity, unitPrice);
        _items.Add(item);
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the quantity and unit price of an existing item in the sale.
    /// </summary>
    /// <param name="productId">The product unique identifier.</param>
    /// <param name="quantity">The new quantity.</param>
    /// <param name="unitPrice">The new unit price.</param>
    public void UpdateItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot update items of a cancelled sale.");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new KeyNotFoundException($"Product with ID {productId} was not found in this sale.");

        if (item.IsCancelled)
            throw new InvalidOperationException("Cannot update a cancelled item.");

        item.SetQuantity(quantity);
        item.UpdatePrice(unitPrice);
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels a specific product item in the sale.
    /// </summary>
    /// <param name="productId">The product unique identifier of the item to cancel.</param>
    public void CancelItem(Guid productId)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot cancel items on an already cancelled sale.");

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new KeyNotFoundException($"Product with ID {productId} was not found in this sale.");

        if (!item.IsCancelled)
        {
            item.Cancel();
            RecalculateTotalAmount();
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Cancels the entire sale transaction, including all of its items.
    /// </summary>
    public void Cancel()
    {
        if (IsCancelled) return;

        IsCancelled = true;
        foreach (var item in _items)
        {
            if (!item.IsCancelled)
            {
                item.Cancel();
            }
        }
        RecalculateTotalAmount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates customer and branch information.
    /// </summary>
    /// <param name="customerId">The new unique customer identifier.</param>
    /// <param name="customerName">The new customer name.</param>
    /// <param name="branchId">The new unique branch identifier.</param>
    /// <param name="branchName">The new branch name.</param>
    public void UpdateCustomerAndBranch(Guid customerId, string customerName, Guid branchId, string branchName)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot update customer or branch of a cancelled sale.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));
        if (branchId == Guid.Empty)
            throw new ArgumentException("Branch ID cannot be empty.", nameof(branchId));
        if (string.IsNullOrWhiteSpace(branchName))
            throw new ArgumentException("Branch name cannot be empty.", nameof(branchName));

        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Recalculates the total amount of the sale based on all non-cancelled items.
    /// </summary>
    public void RecalculateTotalAmount()
    {
        TotalAmount = _items.Where(i => !i.IsCancelled).Sum(i => i.TotalAmount);
    }

    /// <summary>
    /// Generates a unique sale number using timestamp and random sequence.
    /// </summary>
    private static string GenerateSaleNumber()
    {
        var random = new Random();
        return $"SALE-{DateTime.UtcNow:yyyyMMdd}-{random.Next(1000, 9999)}";
    }
}

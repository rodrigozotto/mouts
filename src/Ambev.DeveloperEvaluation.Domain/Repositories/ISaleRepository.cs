using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

/// <summary>
/// Repository interface for Sale entity persistence operations.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Creates a new sale in the repository.
    /// </summary>
    /// <param name="sale">The sale entity to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created sale entity.</returns>
    Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a sale by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The sale entity if found, null otherwise.</returns>
    Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a sale by its unique user-facing sale number.
    /// </summary>
    /// <param name="saleNumber">The user-facing sale number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The sale entity if found, null otherwise.</returns>
    Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale in the repository.
    /// </summary>
    /// <param name="sale">The sale entity to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated sale entity.</returns>
    Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a sale from the repository by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the sale to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the sale was deleted, false if not found.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a paginated, ordered, and filtered list of sales from the database.
    /// </summary>
    /// <param name="page">The page number (1-indexed).</param>
    /// <param name="size">The page size.</param>
    /// <param name="order">The sorting configuration expression.</param>
    /// <param name="customerId">Optional filter by customer identifier.</param>
    /// <param name="branchId">Optional filter by branch identifier.</param>
    /// <param name="isCancelled">Optional filter by cancelled status.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A tuple containing the list of matching sales and the total count.</returns>
    Task<(List<Sale> Items, int TotalCount)> ListAsync(int page, int size, string order, Guid? customerId = null, Guid? branchId = null, bool? isCancelled = null, CancellationToken cancellationToken = default);
}

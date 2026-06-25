using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of <see cref="ISaleRepository"/> using Entity Framework Core and PostgreSQL.
/// </summary>
public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaleRepository"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <inheritdoc />
    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.SaleNumber == saleNumber, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await GetByIdAsync(id, cancellationToken);
        if (sale == null)
            return false;

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<(List<Sale> Items, int TotalCount)> ListAsync(
        int page,
        int size,
        string order,
        Guid? customerId = null,
        Guid? branchId = null,
        bool? isCancelled = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Sales.Include(s => s.Items).AsQueryable();

        if (customerId.HasValue)
        {
            query = query.Where(s => s.CustomerId == customerId.Value);
        }
        if (branchId.HasValue)
        {
            query = query.Where(s => s.BranchId == branchId.Value);
        }
        if (isCancelled.HasValue)
        {
            query = query.Where(s => s.IsCancelled == isCancelled.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(order))
        {
            var orderLower = order.ToLower();
            if (orderLower.Contains("salenumber"))
            {
                query = orderLower.Contains("desc") ? query.OrderByDescending(s => s.SaleNumber) : query.OrderBy(s => s.SaleNumber);
            }
            else if (orderLower.Contains("saledate"))
            {
                query = orderLower.Contains("desc") ? query.OrderByDescending(s => s.SaleDate) : query.OrderBy(s => s.SaleDate);
            }
            else if (orderLower.Contains("totalamount"))
            {
                query = orderLower.Contains("desc") ? query.OrderByDescending(s => s.TotalAmount) : query.OrderBy(s => s.TotalAmount);
            }
            else
            {
                query = query.OrderBy(s => s.SaleNumber);
            }
        }
        else
        {
            query = query.OrderBy(s => s.SaleNumber);
        }

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}

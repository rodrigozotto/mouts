using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

public class ItemCancelledEvent
{
    public Sale Sale { get; }
    public Guid ProductId { get; }

    public ItemCancelledEvent(Sale sale, Guid productId)
    {
        Sale = sale;
        ProductId = productId;
    }
}

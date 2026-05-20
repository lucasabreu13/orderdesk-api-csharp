namespace OrderDesk.Domain.Entities;

public sealed class SalesOrder
{
    private SalesOrder()
    {
    }

    public SalesOrder(Guid customerId, IEnumerable<OrderItem> items)
    {
        var orderItems = items.ToList();
        if (orderItems.Count == 0)
        {
            throw new ArgumentException("Pedido precisa ter pelo menos um item.", nameof(items));
        }

        Id = Guid.NewGuid();
        CustomerId = customerId;
        CreatedAt = DateTimeOffset.UtcNow;
        Status = OrderStatus.Pending;
        Items = orderItems;
        Total = orderItems.Sum(item => item.LineTotal);
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal Total { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];

    public void MarkAsPaid()
    {
        Status = OrderStatus.Paid;
    }
}

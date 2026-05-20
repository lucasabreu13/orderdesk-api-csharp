using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.DTOs;

public sealed record ProductResponse(Guid Id, string Sku, string Name, decimal Price, int StockQuantity)
{
    public static ProductResponse From(Product product) =>
        new(product.Id, product.Sku, product.Name, product.Price, product.StockQuantity);
}

public sealed record CustomerResponse(Guid Id, string Name, string Email)
{
    public static CustomerResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email);
}

public sealed record OrderItemResponse(string Sku, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    DateTimeOffset CreatedAt,
    string Status,
    decimal Total,
    IReadOnlyCollection<OrderItemResponse> Items)
{
    public static OrderResponse From(SalesOrder order) =>
        new(
            order.Id,
            order.CustomerId,
            order.CreatedAt,
            order.Status.ToString(),
            order.Total,
            order.Items.Select(item => new OrderItemResponse(
                item.Sku,
                item.ProductName,
                item.Quantity,
                item.UnitPrice,
                item.LineTotal)).ToList());
}

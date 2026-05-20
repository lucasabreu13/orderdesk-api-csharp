using OrderDesk.Application.Abstractions;
using OrderDesk.Application.DTOs;
using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.Services;

public sealed class OrderService(
    ICustomerRepository customers,
    IProductRepository products,
    IOrderRepository orders)
{
    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            throw new ArgumentException("Informe pelo menos um item para criar o pedido.", nameof(request));
        }

        var customer = await customers.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
        {
            throw new KeyNotFoundException("Cliente nao encontrado.");
        }

        var orderItems = new List<OrderItem>();
        foreach (var item in request.Items)
        {
            var product = await products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Produto {item.ProductId} nao encontrado.");
            }

            product.Reserve(item.Quantity);
            orderItems.Add(new OrderItem(product.Id, product.Sku, product.Name, product.Price, item.Quantity));
        }

        var order = new SalesOrder(customer.Id, orderItems);
        await orders.AddAsync(order, cancellationToken);
        await orders.SaveChangesAsync(cancellationToken);

        return OrderResponse.From(order);
    }

    public async Task<IReadOnlyCollection<OrderResponse>> ListRecentAsync(CancellationToken cancellationToken)
    {
        var recentOrders = await orders.ListRecentAsync(20, cancellationToken);
        return recentOrders.Select(OrderResponse.From).ToList();
    }
}

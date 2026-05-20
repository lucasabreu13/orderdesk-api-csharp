using OrderDesk.Application.Abstractions;
using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.Services;

public sealed class DashboardService(IProductRepository products)
{
    public Task<IReadOnlyCollection<Product>> GetInventoryAlertsAsync(CancellationToken cancellationToken) =>
        products.ListLowStockAsync(5, cancellationToken);
}

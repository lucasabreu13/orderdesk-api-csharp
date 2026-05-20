using Microsoft.EntityFrameworkCore;
using OrderDesk.Application.Abstractions;
using OrderDesk.Domain.Entities;
using OrderDesk.Infrastructure.Persistence;

namespace OrderDesk.Infrastructure.Repositories;

public sealed class EfProductRepository(OrderDeskContext context) : IProductRepository
{
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task<IReadOnlyCollection<Product>> ListAsync(CancellationToken cancellationToken) =>
        await context.Products
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Product>> ListLowStockAsync(int threshold, CancellationToken cancellationToken) =>
        await context.Products
            .Where(product => product.StockQuantity <= threshold)
            .OrderBy(product => product.StockQuantity)
            .ToListAsync(cancellationToken);
}

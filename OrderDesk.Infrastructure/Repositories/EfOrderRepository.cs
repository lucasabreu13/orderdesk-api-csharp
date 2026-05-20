using Microsoft.EntityFrameworkCore;
using OrderDesk.Application.Abstractions;
using OrderDesk.Domain.Entities;
using OrderDesk.Infrastructure.Persistence;

namespace OrderDesk.Infrastructure.Repositories;

public sealed class EfOrderRepository(OrderDeskContext context) : IOrderRepository
{
    public Task<SalesOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public async Task<IReadOnlyCollection<SalesOrder>> ListRecentAsync(int take, CancellationToken cancellationToken) =>
        await context.Orders
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task AddAsync(SalesOrder order, CancellationToken cancellationToken) =>
        context.Orders.AddAsync(order, cancellationToken).AsTask();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}

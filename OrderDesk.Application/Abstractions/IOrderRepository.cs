using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.Abstractions;

public interface IOrderRepository
{
    Task<SalesOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SalesOrder>> ListRecentAsync(int take, CancellationToken cancellationToken);
    Task AddAsync(SalesOrder order, CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

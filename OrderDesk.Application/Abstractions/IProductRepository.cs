using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> ListLowStockAsync(int threshold, CancellationToken cancellationToken);
}

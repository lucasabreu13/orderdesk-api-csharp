using OrderDesk.Domain.Entities;

namespace OrderDesk.Application.Abstractions;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Customer>> ListAsync(CancellationToken cancellationToken);
}

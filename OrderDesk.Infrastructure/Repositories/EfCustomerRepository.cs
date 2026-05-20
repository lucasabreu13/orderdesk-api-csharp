using Microsoft.EntityFrameworkCore;
using OrderDesk.Application.Abstractions;
using OrderDesk.Domain.Entities;
using OrderDesk.Infrastructure.Persistence;

namespace OrderDesk.Infrastructure.Repositories;

public sealed class EfCustomerRepository(OrderDeskContext context) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Customers.FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);

    public async Task<IReadOnlyCollection<Customer>> ListAsync(CancellationToken cancellationToken) =>
        await context.Customers
            .OrderBy(customer => customer.Name)
            .ToListAsync(cancellationToken);
}

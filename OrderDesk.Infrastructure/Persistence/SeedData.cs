using Microsoft.EntityFrameworkCore;
using OrderDesk.Domain.Entities;

namespace OrderDesk.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task EnsureCreatedAsync(OrderDeskContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        context.Customers.AddRange(
            new Customer("ACME Comercial", "compras@acme.local"),
            new Customer("Loja Pinheiros", "ti@lojapinheiros.local"));

        context.Products.AddRange(
            new Product("SKU-1001", "Notebook corporativo", 4290.00m, 8),
            new Product("SKU-1002", "Leitor de codigo de barras", 490.00m, 3),
            new Product("SKU-1003", "Access point Wi-Fi", 780.00m, 4),
            new Product("SKU-1004", "Licenca mensal ERP", 119.90m, 50));

        await context.SaveChangesAsync(cancellationToken);
    }
}

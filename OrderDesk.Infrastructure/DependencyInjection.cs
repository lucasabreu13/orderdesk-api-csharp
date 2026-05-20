using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderDesk.Application.Abstractions;
using OrderDesk.Infrastructure.Persistence;
using OrderDesk.Infrastructure.Repositories;

namespace OrderDesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OrderDeskContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ICustomerRepository, EfCustomerRepository>();
        services.AddScoped<IOrderRepository, EfOrderRepository>();

        return services;
    }
}

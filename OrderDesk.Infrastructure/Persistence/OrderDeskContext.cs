using Microsoft.EntityFrameworkCore;
using OrderDesk.Domain.Entities;

namespace OrderDesk.Infrastructure.Persistence;

public sealed class OrderDeskContext(DbContextOptions<OrderDeskContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesOrder> Orders => Set<SalesOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(product => product.Id);
            entity.HasIndex(product => product.Sku).IsUnique();
            entity.Property(product => product.Sku).HasMaxLength(32).IsRequired();
            entity.Property(product => product.Name).HasMaxLength(120).IsRequired();
            entity.Property(product => product.Price).HasColumnType("decimal(12,2)");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);
            entity.HasIndex(customer => customer.Email).IsUnique();
            entity.Property(customer => customer.Name).HasMaxLength(120).IsRequired();
            entity.Property(customer => customer.Email).HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Total).HasColumnType("decimal(12,2)");
            entity.HasMany(order => order.Items)
                .WithOne()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Sku).HasMaxLength(32).IsRequired();
            entity.Property(item => item.ProductName).HasMaxLength(120).IsRequired();
            entity.Property(item => item.UnitPrice).HasColumnType("decimal(12,2)");
        });
    }
}

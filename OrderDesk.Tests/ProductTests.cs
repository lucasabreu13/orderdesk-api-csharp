using OrderDesk.Domain.Entities;

namespace OrderDesk.Tests;

public sealed class ProductTests
{
    [Fact]
    public void Reserve_DecreasesStock_WhenQuantityIsAvailable()
    {
        var product = new Product("SKU-1", "Monitor", 899.90m, 10);

        product.Reserve(3);

        Assert.Equal(7, product.StockQuantity);
    }

    [Fact]
    public void Reserve_Throws_WhenStockIsNotEnough()
    {
        var product = new Product("SKU-1", "Monitor", 899.90m, 2);

        Assert.Throws<InvalidOperationException>(() => product.Reserve(3));
    }
}

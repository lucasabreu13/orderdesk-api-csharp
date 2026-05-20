namespace OrderDesk.Domain.Entities;

public sealed class Product
{
    private Product()
    {
    }

    public Product(string sku, string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("SKU e obrigatorio.", nameof(sku));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Nome do produto e obrigatorio.", nameof(name));
        }

        if (price < 0)
        {
            throw new ArgumentException("Preco nao pode ser negativo.", nameof(price));
        }

        if (stockQuantity < 0)
        {
            throw new ArgumentException("Estoque nao pode ser negativo.", nameof(stockQuantity));
        }

        Id = Guid.NewGuid();
        Sku = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        Price = price;
        StockQuantity = stockQuantity;
    }

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantidade precisa ser maior que zero.", nameof(quantity));
        }

        if (StockQuantity < quantity)
        {
            throw new InvalidOperationException($"Estoque insuficiente para {Sku}.");
        }

        StockQuantity -= quantity;
    }
}

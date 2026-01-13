List<Product> products = new List<Product>
{
    new Product { Name = "Laptop", Category = "Electronics", Price = 1000, Stock = 5 },
    new Product { Name = "Mouse", Category = "Electronics", Price = 200, Stock = 10 },
    new Product { Name = "Keyboard", Category = "Electronics", Price = 400, Stock = 7 },
    new Product { Name = "Table", Category = "Furniture", Price = 75, Stock = 0 },
    new Product { Name = "Chair", Category = "Furniture", Price = 25, Stock = 0 }
};

var result = products
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Name = g.Key,
        Count = g.Count(),
        AveragePrice = g.Average(p => p.Price)
    });

foreach (var item in result)
{
    Console.WriteLine($"Name: {item.Name}");
    Console.WriteLine($"Count: {item.Count}");
    Console.WriteLine($"Average price: {item.AveragePrice}");
}

public class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public void Print()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Stock: {Stock}");
    }
}
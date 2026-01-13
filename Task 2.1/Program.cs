List<Product> products = new List<Product>
{
    new Product { Name = "Laptop", Category = "Electronics", Price = 1000, Stock = 5 },
    new Product { Name = "Mouse", Category = "Electronics", Price = 200, Stock = 10 },
    new Product { Name = "Keyboard", Category = "Electronics", Price = 400, Stock = 7 },
    new Product { Name = "Table", Category = "Furniture", Price = 75, Stock = 0 },
    new Product { Name = "Chair", Category = "Furniture", Price = 25, Stock = 0 }
};

var susElectronicList = products.Where(p => p.Stock > 0 && p.Category == "Electronics").OrderByDescending(p => p.Price);

foreach (var p in susElectronicList)
    p.Print();

var productNames = products.Select(p => $"Product: {p.Name}-{p.Price}uah");

foreach (var name in productNames)
    Console.WriteLine(name);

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
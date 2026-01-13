List<Product> gucciProducts = new List<Product>
{
    new Product { Name = "GucciSwimsuit", Category = "Clothing", Price = 10001, Stock = 6 },
    new Product { Name = "GucciUnderwear", Category = "Clothing", Price = 2000, Stock = 20 },
    new Product { Name = "GucciRaincoat", Category = "Clothing", Price = 9000, Stock = 5 },
    new Product { Name = "GucciTracksuit", Category = "Clothing", Price = 5000, Stock = 7 },
};

List<Product> poorProducts = new List<Product>
{
    new Product { Name = "GucciSwimsuit", Category = "Clothing", Price = 11, Stock = 0 },
    new Product { Name = "GucciUnderwear", Category = "Clothing", Price = 2, Stock = 20 },
    new Product { Name = "GucciRaincoat", Category = "Clothing", Price = 9, Stock = 5 },
    new Product { Name = "GucciTracksuit", Category = "Clothing", Price = 5, Stock = 7 },
};

bool gucciProductsAllInStock = gucciProducts.All(x => x.Stock > 0);
Console.WriteLine($"Gucci products all in stock: {gucciProductsAllInStock}");
bool oneGucciProductIsExpensive = gucciProducts.Any(x => x.Price > 10000);
Console.WriteLine($"One gucci product is expensive: {oneGucciProductIsExpensive}");

bool poorProductsAllInStock = poorProducts.All(x => x.Stock > 0);
Console.WriteLine($"Poor products all in stock: {poorProductsAllInStock}");
bool onePooorProductIsExpensive = poorProducts.Any(x => x.Price > 10000);
Console.WriteLine($"One poor product is expensive: {onePooorProductIsExpensive}");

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
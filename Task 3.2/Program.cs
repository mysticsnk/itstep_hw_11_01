using Task_3._2.Utils;

List<Product> products = new List<Product>
{
    // Electronics (25)
    new Product { Name = "Laptop", Category = "Electronics", Price = 1000, Stock = 5 },
    new Product { Name = "Gaming Laptop", Category = "Electronics", Price = 1500, Stock = 3 },
    new Product { Name = "Mouse", Category = "Electronics", Price = 200, Stock = 10 },
    new Product { Name = "Keyboard", Category = "Electronics", Price = 400, Stock = 7 },
    new Product { Name = "Monitor", Category = "Electronics", Price = 800, Stock = 4 },
    new Product { Name = "Webcam", Category = "Electronics", Price = 150, Stock = 12 },
    new Product { Name = "Headphones", Category = "Electronics", Price = 300, Stock = 9 },
    new Product { Name = "Microphone", Category = "Electronics", Price = 250, Stock = 6 },
    new Product { Name = "Smartphone", Category = "Electronics", Price = 900, Stock = 8 },
    new Product { Name = "Tablet", Category = "Electronics", Price = 600, Stock = 5 },
    new Product { Name = "Smartwatch", Category = "Electronics", Price = 350, Stock = 11 },
    new Product { Name = "Router", Category = "Electronics", Price = 180, Stock = 7 },
    new Product { Name = "External HDD", Category = "Electronics", Price = 220, Stock = 6 },
    new Product { Name = "USB Flash Drive", Category = "Electronics", Price = 50, Stock = 20 },
    new Product { Name = "Power Bank", Category = "Electronics", Price = 120, Stock = 14 },
    new Product { Name = "Printer", Category = "Electronics", Price = 500, Stock = 4 },
    new Product { Name = "Scanner", Category = "Electronics", Price = 450, Stock = 3 },
    new Product { Name = "Graphics Card", Category = "Electronics", Price = 1200, Stock = 2 },
    new Product { Name = "Motherboard", Category = "Electronics", Price = 700, Stock = 4 },
    new Product { Name = "CPU", Category = "Electronics", Price = 900, Stock = 5 },
    new Product { Name = "RAM 16GB", Category = "Electronics", Price = 320, Stock = 10 },
    new Product { Name = "SSD 1TB", Category = "Electronics", Price = 400, Stock = 8 },
    new Product { Name = "Cooling Fan", Category = "Electronics", Price = 90, Stock = 15 },
    new Product { Name = "UPS", Category = "Electronics", Price = 650, Stock = 3 },
    new Product { Name = "Projector", Category = "Electronics", Price = 1100, Stock = 2 },

    // Furniture (25)
    new Product { Name = "Table", Category = "Furniture", Price = 75, Stock = 0 },
    new Product { Name = "Chair", Category = "Furniture", Price = 25, Stock = 0 },
    new Product { Name = "Office Chair", Category = "Furniture", Price = 180, Stock = 6 },
    new Product { Name = "Desk", Category = "Furniture", Price = 220, Stock = 4 },
    new Product { Name = "Bookshelf", Category = "Furniture", Price = 150, Stock = 3 },
    new Product { Name = "Wardrobe", Category = "Furniture", Price = 600, Stock = 2 },
    new Product { Name = "Bed Frame", Category = "Furniture", Price = 550, Stock = 2 },
    new Product { Name = "Mattress", Category = "Furniture", Price = 700, Stock = 3 },
    new Product { Name = "Nightstand", Category = "Furniture", Price = 90, Stock = 5 },
    new Product { Name = "Sofa", Category = "Furniture", Price = 1200, Stock = 1 },
    new Product { Name = "Coffee Table", Category = "Furniture", Price = 180, Stock = 4 },
    new Product { Name = "Dining Table", Category = "Furniture", Price = 900, Stock = 2 },
    new Product { Name = "Dining Chair", Category = "Furniture", Price = 140, Stock = 8 },
    new Product { Name = "TV Stand", Category = "Furniture", Price = 260, Stock = 3 },
    new Product { Name = "Cabinet", Category = "Furniture", Price = 420, Stock = 2 },
    new Product { Name = "Stool", Category = "Furniture", Price = 60, Stock = 7 },
    new Product { Name = "Bench", Category = "Furniture", Price = 130, Stock = 3 },
    new Product { Name = "Recliner", Category = "Furniture", Price = 950, Stock = 1 },
    new Product { Name = "Drawer Unit", Category = "Furniture", Price = 210, Stock = 4 },
    new Product { Name = "Mirror", Category = "Furniture", Price = 160, Stock = 5 },
    new Product { Name = "Coat Rack", Category = "Furniture", Price = 120, Stock = 6 },
    new Product { Name = "Shoe Rack", Category = "Furniture", Price = 140, Stock = 4 },
    new Product { Name = "Side Table", Category = "Furniture", Price = 110, Stock = 6 },
    new Product { Name = "Shelf Unit", Category = "Furniture", Price = 280, Stock = 3 },
    new Product { Name = "Armchair", Category = "Furniture", Price = 650, Stock = 2 },

    // Groceries (25)
    new Product { Name = "Milk", Category = "Groceries", Price = 2, Stock = 50 },
    new Product { Name = "Bread", Category = "Groceries", Price = 1, Stock = 40 },
    new Product { Name = "Eggs", Category = "Groceries", Price = 3, Stock = 30 },
    new Product { Name = "Cheese", Category = "Groceries", Price = 5, Stock = 25 },
    new Product { Name = "Butter", Category = "Groceries", Price = 4, Stock = 20 },
    new Product { Name = "Rice", Category = "Groceries", Price = 6, Stock = 35 },
    new Product { Name = "Pasta", Category = "Groceries", Price = 3, Stock = 28 },
    new Product { Name = "Chicken Breast", Category = "Groceries", Price = 7, Stock = 18 },
    new Product { Name = "Beef", Category = "Groceries", Price = 10, Stock = 15 },
    new Product { Name = "Apples", Category = "Groceries", Price = 4, Stock = 45 },
    new Product { Name = "Bananas", Category = "Groceries", Price = 3, Stock = 50 },
    new Product { Name = "Oranges", Category = "Groceries", Price = 4, Stock = 42 },
    new Product { Name = "Tomatoes", Category = "Groceries", Price = 3, Stock = 38 },
    new Product { Name = "Potatoes", Category = "Groceries", Price = 5, Stock = 60 },
    new Product { Name = "Onions", Category = "Groceries", Price = 2, Stock = 55 },
    new Product { Name = "Carrots", Category = "Groceries", Price = 2, Stock = 48 },
    new Product { Name = "Cereal", Category = "Groceries", Price = 6, Stock = 22 },
    new Product { Name = "Yogurt", Category = "Groceries", Price = 2, Stock = 30 },
    new Product { Name = "Juice", Category = "Groceries", Price = 4, Stock = 26 },
    new Product { Name = "Coffee", Category = "Groceries", Price = 8, Stock = 19 },
    new Product { Name = "Tea", Category = "Groceries", Price = 5, Stock = 24 },
    new Product { Name = "Sugar", Category = "Groceries", Price = 3, Stock = 40 },
    new Product { Name = "Salt", Category = "Groceries", Price = 1, Stock = 60 },
    new Product { Name = "Flour", Category = "Groceries", Price = 4, Stock = 33 },
    new Product { Name = "Cooking Oil", Category = "Groceries", Price = 7, Stock = 21 },

    // Clothing (25)
    new Product { Name = "T-Shirt", Category = "Clothing", Price = 15, Stock = 25 },
    new Product { Name = "Jeans", Category = "Clothing", Price = 50, Stock = 18 },
    new Product { Name = "Jacket", Category = "Clothing", Price = 120, Stock = 6 },
    new Product { Name = "Sweater", Category = "Clothing", Price = 60, Stock = 10 },
    new Product { Name = "Hoodie", Category = "Clothing", Price = 70, Stock = 12 },
    new Product { Name = "Shorts", Category = "Clothing", Price = 35, Stock = 14 },
    new Product { Name = "Socks", Category = "Clothing", Price = 5, Stock = 40 },
    new Product { Name = "Cap", Category = "Clothing", Price = 20, Stock = 16 },
    new Product { Name = "Sneakers", Category = "Clothing", Price = 90, Stock = 9 },
    new Product { Name = "Boots", Category = "Clothing", Price = 140, Stock = 5 },
    new Product { Name = "Sandals", Category = "Clothing", Price = 45, Stock = 11 },
    new Product { Name = "Belt", Category = "Clothing", Price = 25, Stock = 17 },
    new Product { Name = "Scarf", Category = "Clothing", Price = 30, Stock = 13 },
    new Product { Name = "Gloves", Category = "Clothing", Price = 20, Stock = 15 },
    new Product { Name = "Dress", Category = "Clothing", Price = 110, Stock = 7 },
    new Product { Name = "Skirt", Category = "Clothing", Price = 55, Stock = 8 },
    new Product { Name = "Blouse", Category = "Clothing", Price = 45, Stock = 12 },
    new Product { Name = "Suit", Category = "Clothing", Price = 300, Stock = 3 },
    new Product { Name = "Tie", Category = "Clothing", Price = 30, Stock = 14 },
    new Product { Name = "Coat", Category = "Clothing", Price = 200, Stock = 4 },
    new Product { Name = "Pajamas", Category = "Clothing", Price = 40, Stock = 10 },
    new Product { Name = "Swimsuit", Category = "Clothing", Price = 65, Stock = 6 },
    new Product { Name = "Underwear", Category = "Clothing", Price = 25, Stock = 20 },
    new Product { Name = "Raincoat", Category = "Clothing", Price = 95, Stock = 5 },
    new Product { Name = "Tracksuit", Category = "Clothing", Price = 85, Stock = 7 },
};

var newProducts = products.Page(3, 10);
Console.WriteLine("--- 5 electronics, 5 furniture: ---");
foreach (var item in newProducts)
    item.Print();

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
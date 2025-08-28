using progice4;

Dictionary<int, Product> inventory = new Dictionary<int, Product>();

// Adding 10 products
inventory.Add(101, new Product("Laptop", 5000));
inventory.Add(102, new Product("JBL Speaker", 8000));
inventory.Add(103, new Product("Tablet", 2300));
inventory.Add(104, new Product("Smartphone", 7000));
inventory.Add(105, new Product("Wireless Mouse", 350));
inventory.Add(106, new Product("Keyboard", 450));
inventory.Add(107, new Product("Headphones", 1200));
inventory.Add(108, new Product("Smartwatch", 2500));
inventory.Add(109, new Product("External Hard Drive", 1500));
inventory.Add(110, new Product("Monitor", 4000));

// Display all products
Console.WriteLine("Product Inventory:");
foreach (var item in inventory)
{
    Console.WriteLine($"ProductID: {item.Key}, {item.Value}");
}
namespace InventoryManager
{
    class Program
    { static void Main(string[] args)
        {
            Console.WriteLine("Inventory Manager Started.");

            DisplayProduct("Steel Bolt", 150, 2.99m);
            DisplayProduct("Copper Wire", 12, 15.50m);
            DisplayProduct("PVC Pipe", 35, 8.75m);

            Console.ReadLine();

            static void DisplayProduct(string name, int quantity, decimal price)
            {
                Console.WriteLine($"Product : {name}");
                Console.WriteLine($"Quantity : {quantity}");
                Console.WriteLine($"Price : {price}");
                Console.WriteLine($"Status : {GetStockStatus(quantity)}");
            }

            static string GetStockStatus(int quantity)
             {
                if (quantity <= 20) return "Low Stock";
                if (quantity <= 50) return "Limited Stock";
                return "OK";
             }
            
            Console.ReadLine();
        }
    }
}
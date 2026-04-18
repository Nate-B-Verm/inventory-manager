using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.Services;

namespace InventoryManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inventory Manager Started.");

            // Initialize database and dependencies
            string dbPath = "inventory.db";
            Database database = new Database(dbPath);
            IProductRepository repository = new ProductRepository(database);
            ProductService service = new ProductService(repository);


            // Add products
            service.AddProduct("Steel Bolt", "SKU-001", 2.99m, 150);
            service.AddProduct("Copper Wire", "SKU-002", 15.50m, 12);
            service.AddProduct("PVC Pipe", "SKU-003", 8.75m, 35);
            service.AddProduct("Rubber Seal", "SKU-004", 4.25m, 8);

            // Display all products
            Console.WriteLine("=== ALL PRODUCTS ===");
            List<Product> products = service.GetAllProducts();
            DisplayEntities(products.Cast<InventoryEntity>().ToList());

            // Low Stock Report
            Console.WriteLine("=== LOW STOCK ALERT (<= 20) ===");
            foreach (Product p in service.GetLowStockProducts())
                Console.WriteLine($"    {p.Name} - {p.Quantity} remaining");

            // Update a price
            service.UpdatePrice(1, 3.49m);
            Console.WriteLine("\nPrice updated for Steel Bolt:");

            //Adjust quantity
            service.AdjustQuantity(2, -5);
            Console.WriteLine("\nAdjusted Copper Wire quantity by -5.");

            // Try adding a duplicate SKU - this should be caught
            Console.WriteLine("\n--- Testing duplicate SKU guard ---");
            try
            {
                service.AddProduct("Fake Bolt", "SKU-001", 1.00m, 10);

            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught expected error: {ex.Message}");
            }

            // Deactivate a product
            service.DeactivateProduct(4);
            Console.WriteLine("\nRubber Seal deactivated.");
            Console.WriteLine($"Products Remaining: {service.GetAllProducts().Count}");

            Console.ReadLine();
        }

        static void DisplayProduct(Product p)
        {
            Console.WriteLine($"    [{p.Id}] {p.Name,-15} SKU: {p.SKU,-10} " +
                $"Qty: {p.Quantity,4}   Price: {p.Price:C}" +
                $"Status: {GetStockStatus(p.Quantity)}");
        }

        static string GetStockStatus(int quantity)
        {
            if (quantity <= 20) return "Low";
            if (quantity <= 50) return "Med";
            return "OK";
        }

        static void DisplayEntities(List<InventoryEntity> entities)
        {
            foreach (InventoryEntity e in entities)
            {
                Console.WriteLine($"{e.GetDisplayName()}");
            }
        }
    }
}
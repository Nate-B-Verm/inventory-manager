namespace InventoryManager.Models
{
    public class Product : InventoryEntity
    {
        // Properties
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        
        // Constructor
        public Product(string name, string sku, decimal price, int quantity)
            :base(name)
        {
            SKU = sku;
            Price = price;
            Quantity = quantity;
        }

        public override string GetDisplayName()
        {
            return $"{Name} ({SKU})";
        }
    } 
}

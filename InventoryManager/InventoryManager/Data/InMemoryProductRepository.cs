using InventoryManager.Models;

namespace InventoryManager.Data
{
    public class InMemoryProductRepository : IProductRepository
    {
        // Private data store — nothing outside this class touches this directly
        private List<Product> _products = new List<Product>();
        private int _nextId = 1;

        // ─── CREATE ──────────────────────────────────────────────
        public int Add(Product product)
        {
            if (SKUExists(product.SKU))
                throw new InvalidOperationException($"A product with SKU '{product.SKU}' already exists.");

            product.Id = _nextId++;
            _products.Add(product);
            return product.Id;
        }

        // ─── READ ─────────────────────────────────────────────────
        public List<Product> GetAll()
        {
            return _products.Where(p => p.IsActive).ToList();
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id && p.IsActive);
        }

        public List<Product> GetLowStock(int threshold = 20)
        {
            return _products.Where(p => p.IsActive && p.Quantity <= threshold).ToList();
        }

        // ─── UPDATE ───────────────────────────────────────────────
        public void UpdatePrice(int id, decimal price)
        {
            Product? product = GetById(id);

            if (product == null)
                throw new KeyNotFoundException($"Product ID {id} not found.");

            product.Price = price;
        }

        public void UpdateQuantity(int id, int quantity)
        {
            Product? product = GetById(id);

            if (product == null)
                throw new KeyNotFoundException($"Product ID {id} not found.");

            product.Quantity = quantity;
        }

        // ─── DELETE (Soft) ────────────────────────────────────────
        public void Deactivate(int id)
        {
            Product? product = GetById(id);

            if (product == null)
                throw new KeyNotFoundException($"Product ID {id} not found.");

            product.IsActive = false;
        }

        public bool SKUExists(string sku)
        {
            return _products.Any(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
        }
    }
}

using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        // ─── CREATE ───────────────────────────────────────────────
        public Product AddProduct(string name, string sku, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU cannot be empty.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            if (_repository.SKUExists(sku))
                throw new InvalidOperationException($"A product with SKU '{sku}' already exists.");

            Product product = new Product(name, sku, price, quantity);
            product.Id = _repository.Add(product);
            return product;
        }

        // ─── READ ─────────────────────────────────────────────────
        public List<Product> GetAllProducts()
        {
            return _repository.GetAll();
        }

        public Product? GetProductById(int id)
        {
            return _repository.GetById(id);
        }

        public List<Product> GetLowStockProducts(int threshold = 20)
        {
            return _repository.GetLowStock(threshold);
        }

        // ─── UPDATE ───────────────────────────────────────────────
        public void UpdatePrice(int productId, decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            Product? product = GetProductById(productId);
            if (product == null)
                throw new KeyNotFoundException($"Product ID {productId} not found.");

            _repository.UpdatePrice(productId, newPrice);
        }

        public void AdjustQuantity(int productId, int adjustment)
        {
            Product? product = GetProductById(productId);
            if (product == null)
                throw new KeyNotFoundException($"Product ID {productId} not found.");

            int newQuantity = product.Quantity + adjustment;
            if (newQuantity < 0)
                throw new InvalidOperationException("Adjustment would result in negative stock.");

            _repository.UpdateQuantity(productId, newQuantity);
        }

        // ─── DELETE ───────────────────────────────────────────────
        public void DeactivateProduct(int productId)
        {
            Product? product = GetProductById(productId);
            if (product == null)
                throw new KeyNotFoundException($"Product ID {productId} not found.");

            _repository.Deactivate(productId);
        }
    }
}
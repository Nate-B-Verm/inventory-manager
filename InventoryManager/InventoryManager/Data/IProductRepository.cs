using InventoryManager.Models;

namespace InventoryManager.Data
{
    public interface IProductRepository
    {
        int Add(Product product);
        List<Product> GetAll();
        Product? GetById(int id);
        bool SKUExists(string sku);
        List<Product> GetLowStock(int threshold);
        void UpdatePrice(int id, decimal price);
        void UpdateQuantity(int id, int quantity);
        void Deactivate(int id);
    }
}

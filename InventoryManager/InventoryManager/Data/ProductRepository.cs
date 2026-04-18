using Dapper;
using InventoryManager.Models;
using System.Data;

namespace InventoryManager.Data
{
    public class ProductRepository : IProductRepository
    {
        private readonly Database _database;

        public ProductRepository(Database database)
        {
            _database = database;
        }

        // ----- CREATE -----
        public int Add(Product product)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = @"
                INSERT INTO Products (Name, SKU, Price, Quantity, IsActive, DateAdded)
                VALUES (@Name, @SKU, @Price, @Quantity, @IsActive, @DateAdded);
                SELECT last_insert_rowid();";

            // Dapper maps the Product object's properties to the @ parameters
            // User input never touches the query string - SQL injection impossible
            return connection.ExecuteScalar<int>(sql, product);
        }

        // ----- READ -----
        public List<Product> GetAll()
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "SELECT * FROM Products WHERE IsActive = 1;";
            return connection.Query<Product>(sql).ToList();
        }

        public Product? GetById(int id)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "SELECT * FROM Products WHERE Id = @Id AND IsActive = 1;";
            return connection.QueryFirstOrDefault<Product>(sql, new { Id = id });
        }

        public bool SKUExists(string sku)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "SELECT COUNT(1) FROM Products WHERE SKU = @SKU;";
            return connection.ExecuteScalar<int>(sql, new { SKU = sku }) > 0;
        }

        public List<Product> GetLowStock(int threshold)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "SELECT * FROM Products" +
                "           WHERE IsActive = 1 AND Quantity <= @Threshold;";
            return connection.Query<Product>(sql, new { Threshold = threshold }).ToList();
        }

        // ----- UPDATE -----
        public void UpdatePrice(int id, decimal price)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "UPDATE Products SET Price = @Price WHERE Id = @Id;";
            connection.Execute(sql, new { Price = price, Id = id });
        }

        public void UpdateQuantity(int id, int quantity)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "UPDATE Products SET Quantity = @Quantity WHERE Id = @Id;";
            connection.Execute(sql, new { Quantity = quantity, Id = id });
        }

        // ----- DELETE (Soft) -----
        public void Deactivate(int id)
        {
            using IDbConnection connection = _database.GetConnection();

            string sql = "UPDATE Products SET IsActive = 0 WHERE Id = @Id;";
            connection.Execute(sql, new { Id = id });
        }
    }
}

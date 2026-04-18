using System.Data;
using Microsoft.Data.Sqlite;

namespace InventoryManager.Data
{
    public class Database
    {
        private readonly string _connectionString;

        public Database(string databasePath)
        {
            _connectionString = $"Data Source={databasePath};";
            InitializeDatabase();
        }

        // Returns an open connection - callers use this to run queries
        public IDbConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        // Creates tables if they don't exist
        private void InitializeDatabase() {
            using IDbConnection connection = GetConnection();
            connection.Open();

            string createProducts = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    SKU TEXT NOT NULL UNIQUE,
                    Price REAL NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    DateAdded TEXT NOT NULL
                );";

            string createSuppliers = @"
                CREATE TABLE IF NOT EXISTS Suppliers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    ContactEmail TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );";

            string createStockMovements = @"
                CREATE TABLE IF NOT EXISTS StockMovements (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    Type TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    Reason TEXT NOT NULL,
                    MovementDate TEXT NOT NULL,
                    FOREIGN KEY(ProductId) REFERENCES Products(Id)
                );";

            using IDbCommand cmd = connection.CreateCommand();

            cmd.CommandText = createProducts;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createSuppliers;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createStockMovements;
            cmd.ExecuteNonQuery();
        }
    }
}

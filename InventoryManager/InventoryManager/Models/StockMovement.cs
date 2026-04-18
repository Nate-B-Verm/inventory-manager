namespace InventoryManager.Models
{
    public enum MovementType
    {
        StockIn,
        StockOut,
        Adjustment
    }
    public class StockMovement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public MovementType Type { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime MovementDate { get; set; }

        public StockMovement(int productId, MovementType type, int quantity, string reason)
        {
            ProductId = productId;
            Type = type;
            Quantity = quantity;
            Reason = reason;
            MovementDate = DateTime.Now;
        }
    }
}

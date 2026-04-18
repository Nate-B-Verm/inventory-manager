namespace InventoryManager.Models
{
    public abstract class InventoryEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime DateAdded { get; set; }

        protected InventoryEntity(string name) {
            Name = name;
            IsActive = true;
            DateAdded = DateTime.Now;
            }

        public abstract string GetDisplayName();
            
        public void Deactivate() {
            IsActive = false;
        } 
    }
}

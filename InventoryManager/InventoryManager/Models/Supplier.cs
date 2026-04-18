namespace InventoryManager.Models
{
    public class Supplier : InventoryEntity
    {
       public string ContactEmail { get; set; } = string.Empty;
        public string Phone {  get; set; } = string.Empty;

        public Supplier(string name, string contactEmail, string phone)
            :base(name)
        {
            ContactEmail = contactEmail;
            Phone = phone;
        }

        public override string GetDisplayName()
        {
            return $"{Name} ({ContactEmail})";
        }
    }
}


namespace Inventory.Web.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }
        public int AvailQuantity { get; set; }

        public Status Status { get; set; }

    }
}

namespace Inventory.Web
{
    public enum Status
    {
        Ok, Defective
    }
}
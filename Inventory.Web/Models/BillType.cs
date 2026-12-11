using System.ComponentModel.DataAnnotations;

namespace Inventory.Web.Models
{
    public class BillType
    {
        public int BillTypeId { get; set; }
        [Required]
        public string BillTypeName { get; set; }

        public string Description { get; set; }
    }
}

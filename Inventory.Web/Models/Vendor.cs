using System.ComponentModel.DataAnnotations;

namespace Inventory.Web.Models
{
    public class Vendor
    {
        public int VendorId { get; set; }
        [Required]
        public string VendorName { get; set; }
        [Display(Name = "Vendor Type")]
        public int VendorTypeId { get; set; }
        [Display(Name = "Street Address")]

        public string Address { get; set; }
        public string City { get; set; }

        public string State { get; set; }
        [Display(Name = "Zip Code")]

        public string Zipcode { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        [Display(Name = "ContactPerson")]
        public string ContactPerson { get; set; }


    }
}

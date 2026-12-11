using Microsoft.AspNetCore.Identity;

namespace Inventory.Web.Models
{
    public class AppOrder : IdentityUser
    {
        public string Name { get; set; }
        public string Address { get; set; }
        
        public string City { get; set; }

        public string Pincode { get; set; }
    }
}

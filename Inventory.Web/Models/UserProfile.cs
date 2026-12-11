using System.Globalization;

namespace Inventory.Web.Models
{
    public class UserProfile
    {
        public int UserProfileId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string OldPassword { get; set; }
        public string ProfilePicture { get; set; }
        public string AppUserId { get; set; }
    }
}

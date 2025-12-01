using Microsoft.AspNetCore.Identity;

namespace BlogWeb.Models
{
    public class User : IdentityUser
    {
        public required string FullName { get; set; }
    }
}

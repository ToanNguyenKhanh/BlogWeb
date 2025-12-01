using System.ComponentModel.DataAnnotations;

namespace BlogWeb.Models
{
    public class VerifyEmailViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}

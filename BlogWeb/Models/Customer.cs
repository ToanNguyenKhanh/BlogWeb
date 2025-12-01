using System.ComponentModel.DataAnnotations;

namespace BlogWeb.Models
{
    public class Customer
    {
        [Key]
        [Required]
        public int CustomerId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public required string Password { get; set; }
        public string? Address { get; set; }
    }
}

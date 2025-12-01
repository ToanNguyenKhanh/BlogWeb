using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogWeb.Models
{
    public class Product
    {
        [Key]
        [Column("Product_id")]
        public int ProductId { get; set; }
        [Column("Product_Name")]
        public string? ProductName { get; set; }
        [Column("Product_Weight")]
        public string? ProductWeight { get; set; }
        [Column("Product_Length")]
        public double? ProductLength { get; set; }
        [Column("Product_Width")]
        public decimal? ProductWidth { get; set;  }
    }
}

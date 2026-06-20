using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2387701131_NguyenPhiPhuc_TH4.Models
{
    public class ProductImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string ImageUrl { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}

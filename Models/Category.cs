using System.ComponentModel.DataAnnotations;

namespace _2387701131_NguyenPhiPhuc_TH4.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100)]
        public required string Name { get; set; } // Đảm bảo thuộc tính này có chữ N viết hoa

        public List<Product>? Products { get; set; }
    }
}
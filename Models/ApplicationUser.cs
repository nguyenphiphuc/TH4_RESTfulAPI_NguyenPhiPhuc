using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace _2387701131_NguyenPhiPhuc_TH4.Models
{
    // Mở rộng bảng User mặc định của Identity với các trường bổ sung
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Họ không được để trống")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        [Range(1, 150, ErrorMessage = "Tuổi phải từ 1 đến 150")]
        public int? Age { get; set; }
    }
}

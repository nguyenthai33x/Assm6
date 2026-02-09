using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStoreAPI.Models
{
    public class NguoiDung : IdentityUser
    {
        [Key]
        public string MaNguoiDung
        {
            get => Id;  
            set => Id = value;
        }
        [Required]
        [EmailAddress]
        public override string Email { get; set; }

        [NotMapped]
        public string MatKhau { get; set; }

        public string HoTen { get; set; }
        public string SDT { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }

        public string MaVaiTro { get; set; }

        public string TenVaiTro { get; set; }

        public bool TrangThai { get; set; }

        public ICollection<HoaDon> HoaDons { get; set; }
        public ICollection<GioHang> GioHangs { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStoreAPI.Models
{
    public class GioHang
    {
        [Key]
        public string MaGH { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MaNguoiDung { get; set; }

        [ForeignKey("MaNguoiDung")]
        public NguoiDung NguoiDung { get; set; }

        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}

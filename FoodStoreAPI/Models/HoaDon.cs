using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStoreAPI.Models
{
    public class HoaDon
    {
        [Key]
        public string MaHD { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public string MaNguoiDung { get; set; }
        [ForeignKey("MaNguoiDung")]
        public NguoiDung NguoiDung { get; set; }
        [Required]
        public string TrangThai { get; set; }
        [Required]
        public decimal TongTien {  get; set; }
        public DateTime NgayTaoHD { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}

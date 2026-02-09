using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStoreAPI.Models
{
    public class LichSuDatHang
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MaNguoiDung { get; set; }

        [ForeignKey("MaNguoiDung")]
        public NguoiDung NguoiDung { get; set; }

        [Required]
        public decimal TongTien {  get; set; }

        [Required]
        public string MaHD { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon HoaDon { get; set; }

        public DateTime NgayHoanThanh { get; set; }
    }
}

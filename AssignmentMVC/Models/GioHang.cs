using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC.Models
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

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC.Models
{
    public class ChiTietGioHang
    {
        [Key]
        public string MaCTGH { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MaGH { get; set; }

        [ForeignKey("MaGH")]
        public GioHang GioHang { get; set; }

        [Required]
        public string MaMon { get; set; }

        [ForeignKey("MaMon")]
        public MonAn MonAn { get; set; }

        [Required]
        public decimal DonGia { get; set; }

        [Required]
        public int SoLuong { get; set; }
    }
}

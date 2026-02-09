using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public string MaCTHD { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MaHD { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon HoaDon { get; set; }

        [Required]
        public string MaMon { get; set; }

        [ForeignKey("MaMon")]
        public MonAn MonAn { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }
    }
}

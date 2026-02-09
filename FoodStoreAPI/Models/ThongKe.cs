using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStoreAPI.Models
{
    public class ThongKe
    {
        [Key]
        public string MaThongKe { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MaMon { get; set; }

        [ForeignKey("MaMon")]
        public MonAn MonAn { get; set; }

        [Required]
        public decimal DoanhThu { get; set; }

        public DateTime Ngay { get; set; }
    }
}

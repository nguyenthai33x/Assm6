using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FoodStoreAPI.Models
{
    public class MonAn
    {
        [Key]
        public string MaMon { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string TenMon { get; set; }

        [Required]
        public decimal GiaMon { get; set; }

        public string? AnhMon { get; set; }
        public bool TrangThai { get; set; } 

        [Required]
        public string MaLoai { get; set; }

        [ForeignKey("MaLoai")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public LoaiMon? LoaiMon { get; set; }
    }
}

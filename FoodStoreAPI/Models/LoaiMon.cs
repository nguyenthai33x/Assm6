using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FoodStoreAPI.Models
{
    public class LoaiMon
    {
        [Key]
        public string MaLoai { get; set; }
        [JsonIgnore]
        public ICollection<MonAn> MonAns { get; set; }
        [Required]
        public string TenLoai { get; set; }

        public string MoTa { get; set; }
        public bool TrangThai { get; set; }
        
    }
}

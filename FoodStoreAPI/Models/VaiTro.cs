using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FoodStoreAPI.Models
{
    public class VaiTro : IdentityRole
    {
        [Key]
        public string MaVaiTro { get; set; } 

        [Required]
        public string TenVaiTro { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;


namespace AssignmentMVC.Models
{
    public class VaiTro : IdentityRole
    {
        [Key]
        public string MaVaiTro { get; set; }

        [Required]
        public string TenVaiTro { get; set; }
    }
}

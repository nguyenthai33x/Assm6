using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json.Serialization;


namespace FoodStoreAPI.DTO
{
    public class MonAnCreateDto
    {
        [Required]
        [FromForm(Name = "MaMon")]  
        public string MaMon { get; set; }

        [Required]
        [FromForm(Name = "TenMon")]
        public string TenMon { get; set; }

        [Required]
        [FromForm(Name = "GiaMon")]
        public decimal GiaMon { get; set; }

        [Required]
        [FromForm(Name = "MaLoai")]
        public string MaLoai { get; set; }
    }


}

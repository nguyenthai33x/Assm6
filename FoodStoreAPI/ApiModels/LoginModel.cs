using System.ComponentModel.DataAnnotations;

namespace FoodStoreAPI.ApiModels
{
    public class LoginModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string MatKhau { get; set; }
    }
}

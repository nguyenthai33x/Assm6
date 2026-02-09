using System.ComponentModel.DataAnnotations;

namespace AssignmentMVC.MVCModels
{
    public class LoginModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string MatKhau { get; set; }
    }
}

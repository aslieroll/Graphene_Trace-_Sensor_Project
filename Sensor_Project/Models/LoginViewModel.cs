using System.ComponentModel.DataAnnotations;

namespace Sensor_Project.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "A username is required.")]
        [Display(Name = "User Name")]
        public string Username { get; set; }

        [Required(ErrorMessage = "A password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}
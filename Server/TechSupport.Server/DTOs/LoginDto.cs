using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Login { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }
}

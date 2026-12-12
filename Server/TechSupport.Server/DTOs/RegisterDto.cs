using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = "";

        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = "";

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }
}

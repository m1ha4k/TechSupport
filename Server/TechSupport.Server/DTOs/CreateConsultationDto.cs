using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{
    public class CreateConsultationDto
    {
        [Required]
        [StringLength(2000)]
        public string Problem { get; set; } = "";
    }
}
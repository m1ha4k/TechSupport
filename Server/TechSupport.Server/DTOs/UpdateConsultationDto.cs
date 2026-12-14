using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{
    public class UpdateConsultationDto
    {
        [Required]
        [StringLength(4000)]
        public string AttemptedActions { get; set; } = "";

        public bool IsSolved { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{
    public class CreateRequestDto
    {
        [Range(1, uint.MaxValue)]
        public uint EquipmentId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        public int? AiConsultationId { get; set; }
    }
}

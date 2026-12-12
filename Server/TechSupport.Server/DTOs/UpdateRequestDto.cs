using System.ComponentModel.DataAnnotations;

namespace TechSupport.Server.DTOs
{

    public class UpdateRequestDto
    {
        [Range(1, 4)]
        public int StatusId { get; set; }

        public string? Result { get; set; }
    }
}

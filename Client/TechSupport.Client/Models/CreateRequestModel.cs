namespace TechSupport.Client.Models
{
    public class CreateRequestModel
    {
        public uint EquipmentId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public int? AiConsultationId { get; set; }
    }
}
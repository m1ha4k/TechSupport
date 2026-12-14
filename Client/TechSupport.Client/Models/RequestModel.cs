namespace TechSupport.Client.Models
{
    public class RequestModel
    {
        public int Id { get; set; }

        public uint EquipmentId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Employee { get; set; } = "";

        public string Status { get; set; } = "";

        public string CreatedAt { get; set; } = "";

        public string Recommendations { get; set; } = "";

        public string AttemptedActions { get; set; } = "";

        public string Result { get; set; } = "";
    }
}
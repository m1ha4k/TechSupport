using System;

namespace TechSupport.Client.Models
{
    public class RequestModel
    {
        public int Id { get; set; }

        public uint EquipmentId { get; set; }

        // Информация об оборудовании из внешней системы
        public EquipmentModel? Equipment { get; set; }

        // Отображение оборудования в таблице заявок
        public string EquipmentDisplayName
        {
            get
            {
                return Equipment?.DisplayName
                    ?? $"Оборудование №{EquipmentId}";
            }
        }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Employee { get; set; } = "";

        public int StatusId { get; set; }

        public string Status { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public string? Result { get; set; }

        public ConsultationDetails? AiConsultation { get; set; }

        public string Recommendations =>
            AiConsultation?.Recommendations ?? "";

        public string AttemptedActions =>
            AiConsultation?.AttemptedActions ?? "";
    }

    public class ConsultationDetails
    {
        public string? Recommendations { get; set; }

        public string? AttemptedActions { get; set; }
    }
}
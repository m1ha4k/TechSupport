using System;

namespace TechSupport.Client.Models
{
    public class ConsultationModel
    {
        public int Id { get; set; }

        public string Problem { get; set; } = "";

        public string Recommendations { get; set; } = "";

        public string? AttemptedActions { get; set; }

        public bool IsSolved { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Result =>
            IsSolved ? "Устранена" : "Не устранена";
    }
}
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

        // Отображение номера аудитории
        public string RoomNumber
        {
            get
            {
                if (string.IsNullOrWhiteSpace(
                    Equipment?.CurrentRoomNumber))
                {
                    return "Не указана";
                }

                return Equipment.CurrentRoomNumber.Trim();
            }
        }

        // Название заявки
        public string Title { get; set; } = "";

        // Описание неисправности
        public string Description { get; set; } = "";

        // ФИО сотрудника
        public string Employee { get; set; } = "";

        // Идентификатор статуса
        public int StatusId { get; set; }

        // Название статуса
        public string Status { get; set; } = "";

        // Дата создания заявки
        public DateTime CreatedAt { get; set; }

        // Результат ремонта
        public string? Result { get; set; }

        // Информация о консультации GigaChat
        public ConsultationDetails? AiConsultation { get; set; }

        // Рекомендации GigaChat
        public string Recommendations =>
            AiConsultation?.Recommendations ?? "";

        // Выполненные действия сотрудника
        public string AttemptedActions =>
            AiConsultation?.AttemptedActions ?? "";
    }

    // Дополнительная информация о консультации
    public class ConsultationDetails
    {
        public string? Recommendations { get; set; }

        public string? AttemptedActions { get; set; }
    }
}

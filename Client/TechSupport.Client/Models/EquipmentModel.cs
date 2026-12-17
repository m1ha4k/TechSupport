using System;

namespace TechSupport.Client.Models
{
    public class EquipmentModel
    {
        public uint Id { get; set; }

        public int? UserId { get; set; }

        public string? Name { get; set; }

        public string? InventoryNumber { get; set; }

        public string? EquipmentTypeName { get; set; }

        public string? Characteristics { get; set; }

        public int? CurrentRoomId { get; set; }

        public int? CurrentMolId { get; set; }

        public DateTime? CommissionedAt { get; set; }

        public string? Status { get; set; }

        public string? ImageUrl { get; set; }

        public string? Comment { get; set; }

        public string? CurrentRoomNumber { get; set; }

        public string? CurrentMolFullName { get; set; }

        // Отображение оборудования в выпадающем списке
        public string DisplayName
        {
            get
            {
                return $"{Name ?? "Оборудование"} " +
                       $"(Инв. № {InventoryNumber ?? "Не указан"})";
            }
        }

        // Отображение информации о расположении оборудования
        public string Location
        {
            get
            {
                return $"Кабинет: {CurrentRoomNumber ?? "Не указан"}";
            }
        }
    }
}
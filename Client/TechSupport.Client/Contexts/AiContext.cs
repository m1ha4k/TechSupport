using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;

namespace TechSupport.Client.Contexts
{
    public class AiContext
    {
        // Получение рекомендаций GigaChat
        public async Task<ConsultationModel?> CreateConsultationAsync(
            CreateConsultationModel model)
        {
            using HttpResponseMessage response =
                await ApiContext.Client.PostAsJsonAsync(
                    "ai/consultations", model);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ConsultationModel>();
        }

        // Получение истории консультаций
        public async Task<List<ConsultationModel>> GetConsultationsAsync()
        {
            return await ApiContext.Client
                .GetFromJsonAsync<List<ConsultationModel>>(
                    "ai/consultations")
                ?? new List<ConsultationModel>();
        }

        // Сохранение результата консультации
        public async Task<bool> UpdateConsultationAsync(
            int id, UpdateConsultationModel model)
        {
            using HttpResponseMessage response =
                await ApiContext.Client.PutAsJsonAsync(
                    $"ai/consultations/{id}", model);

            return response.IsSuccessStatusCode;
        }
    }
}
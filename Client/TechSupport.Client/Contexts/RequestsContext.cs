using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;

namespace TechSupport.Client.Contexts
{
    public class RequestsContext
    {
        // Получение списка заявок
        public async Task<List<RequestModel>> GetRequestsAsync()
        {
            return await ApiContext.Client
                .GetFromJsonAsync<List<RequestModel>>("requests")
                ?? throw new System.Text.Json.JsonException();
        }

        // Создание заявки
        public async Task<bool> CreateRequestAsync(
            CreateRequestModel model)
        {
            using HttpResponseMessage response =
                await ApiContext.Client.PostAsJsonAsync(
                    "requests", model);

            return response.IsSuccessStatusCode;
        }

        // Изменение статуса и результата ремонта
        public async Task<bool> UpdateRequestAsync(
            int id, UpdateRequestModel model)
        {
            using HttpResponseMessage response =
                await ApiContext.Client.PutAsJsonAsync(
                    $"requests/{id}", model);

            return response.IsSuccessStatusCode;
        }
    }
}
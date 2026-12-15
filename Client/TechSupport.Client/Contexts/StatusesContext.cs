using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;

namespace TechSupport.Client.Contexts
{
    public class StatusesContext
    {
        // Получение списка статусов
        public async Task<List<StatusModel>> GetStatusesAsync()
        {
            return await ApiContext.Client
                .GetFromJsonAsync<List<StatusModel>>("statuses")
                ?? new List<StatusModel>();
        }
    }
}
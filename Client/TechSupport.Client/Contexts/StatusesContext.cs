using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class StatusesContext
    {
        // Получение списка статусов заявок
        public async Task<List<StatusModel>> GetStatusesAsync()
        {
            Logger.Info("Загрузка списка статусов заявок");

            try
            {
                var statuses = await ApiContext.Client
                    .GetFromJsonAsync<List<StatusModel>>("statuses")
                    ?? new List<StatusModel>();

                if (statuses.Count == 0)
                {
                    Logger.Warning(
                        "Список статусов заявок пуст");
                }
                else
                {
                    Logger.Info(
                        $"Список статусов успешно загружен. " +
                        $"Количество: {statuses.Count}");
                }

                return statuses;
            }
            catch (Exception ex)
            {
                Logger.ApiError(
                    "Получение списка статусов заявок", ex);

                throw;
            }
        }
    }
}

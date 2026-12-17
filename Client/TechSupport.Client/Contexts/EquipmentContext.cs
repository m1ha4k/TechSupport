using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class EquipmentContext
    {
        // Получение списка оборудования
        public async Task<List<EquipmentModel>> GetEquipmentAsync()
        {
            Logger.Info("Загрузка списка оборудования");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.GetAsync("Equipment");

                if (!response.IsSuccessStatusCode)
                {
                    Logger.Info(
                        $"Ошибка загрузки оборудования. " +
                        $"Код: {(int)response.StatusCode}");

                    response.EnsureSuccessStatusCode();
                }

                var equipment = await response.Content
                    .ReadFromJsonAsync<List<EquipmentModel>>();

                Logger.Info(
                    $"Список оборудования загружен. " +
                    $"Количество: {equipment?.Count ?? 0}");

                return equipment ?? new List<EquipmentModel>();
            }
            catch (Exception ex)
            {
                Logger.Info(
                    $"Ошибка получения оборудования: {ex.Message}");

                throw;
            }
        }

        // Получение оборудования по идентификатору
        public async Task<EquipmentModel?> GetEquipmentByIdAsync(
            uint id)
        {
            Logger.Info($"Загрузка оборудования с ID {id}");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.GetAsync(
                        $"Equipment/{id}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    Logger.Info(
                        $"Оборудование с ID {id} не найдено");

                    return null;
                }

                response.EnsureSuccessStatusCode();

                var equipment = await response.Content
                    .ReadFromJsonAsync<EquipmentModel>();

                Logger.Info(
                    $"Оборудование с ID {id} загружено");

                return equipment;
            }
            catch (Exception ex)
            {
                Logger.Info(
                    $"Ошибка получения оборудования: {ex.Message}");

                throw;
            }
        }
    }
}
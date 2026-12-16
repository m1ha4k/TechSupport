using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class AiContext
    {
        // Получение рекомендаций GigaChat
        public async Task<ConsultationModel?> CreateConsultationAsync(
            CreateConsultationModel model)
        {
            Logger.Info("Отправка запроса на получение рекомендаций GigaChat");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PostAsJsonAsync(
                        "ai/consultations", model);

                response.EnsureSuccessStatusCode();

                var consultation = await response.Content
                    .ReadFromJsonAsync<ConsultationModel>();

                if (consultation == null ||
                    string.IsNullOrWhiteSpace(
                        consultation.Recommendations))
                {
                    Logger.Warning(
                        "Получены пустые рекомендации GigaChat");

                    return null;
                }

                Logger.Info(
                    $"Рекомендации GigaChat успешно получены. " +
                    $"Консультация №{consultation.Id}");

                return consultation;
            }
            catch (Exception ex)
            {
                LogError("Получение рекомендаций GigaChat", ex);

                throw;
            }
        }

        // Получение истории консультаций
        public async Task<List<ConsultationModel>> GetConsultationsAsync()
        {
            Logger.Info("Загрузка истории консультаций");

            try
            {
                var consultations = await ApiContext.Client
                    .GetFromJsonAsync<List<ConsultationModel>>(
                        "ai/consultations")
                    ?? new List<ConsultationModel>();

                Logger.Info(
                    $"История консультаций загружена. " +
                    $"Количество: {consultations.Count}");

                return consultations;
            }
            catch (Exception ex)
            {
                LogError("Загрузка истории консультаций", ex);

                throw;
            }
        }

        // Сохранение результата консультации
        public async Task<bool> UpdateConsultationAsync(
            int id, UpdateConsultationModel model)
        {
            Logger.Info(
                $"Сохранение результата консультации №{id}");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PutAsJsonAsync(
                        $"ai/consultations/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info(
                        $"Консультация №{id} успешно сохранена");

                    if (model.IsSolved)
                    {
                        Logger.Info(
                            $"Консультация №{id}. Проблема решена");
                    }
                    else
                    {
                        Logger.Info(
                            $"Консультация №{id}. Проблема не решена");
                    }

                    return true;
                }

                LogHttpError(
                    $"Сохранение консультации №{id}",
                    (int)response.StatusCode);

                return false;
            }
            catch (Exception ex)
            {
                LogError(
                    $"Сохранение консультации №{id}", ex);

                throw;
            }
        }

        // Обработка исключений
        private void LogError(string operation, Exception ex)
        {
            if (ex is HttpRequestException httpException &&
                httpException.StatusCode.HasValue)
            {
                LogHttpError(
                    operation,
                    (int)httpException.StatusCode.Value);
            }
            else if (ex is TaskCanceledException)
            {
                Logger.Error(
                    $"{operation}. Запрос отменён или превышено время ожидания");
            }
            else if (ex is HttpRequestException)
            {
                Logger.Error(
                    $"{operation}. Ошибка сетевого соединения");
            }
            else
            {
                Logger.Error(
                    $"{operation}. Ошибка: {ex.GetType().Name}");
            }
        }

        // Обработка кодов ответа сервера
        private void LogHttpError(string operation, int code)
        {
            if (code >= 400 && code < 500)
            {
                Logger.Warning(
                    $"{operation}. Ошибка запроса HTTP {code}");
            }
            else
            {
                Logger.Error(
                    $"{operation}. Ошибка HTTP {code}");
            }
        }
    }
}

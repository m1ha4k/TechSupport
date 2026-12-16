using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class RequestsContext
    {
        // Получение списка заявок
        public async Task<List<RequestModel>> GetRequestsAsync()
        {
            Logger.Info("Загрузка списка заявок");

            try
            {
                var requests = await ApiContext.Client
                    .GetFromJsonAsync<List<RequestModel>>("requests")
                    ?? throw new System.Text.Json.JsonException();

                Logger.Info(
                    $"Список заявок загружен. Количество: {requests.Count}");

                return requests;
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode.HasValue)
            {
                LogHttpError(
                    "Получение заявок",
                    (int)ex.StatusCode.Value);

                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка получения заявок: {ex.GetType().Name}");

                throw;
            }
        }

        // Создание заявки
        public async Task<bool> CreateRequestAsync(
            CreateRequestModel model)
        {
            Logger.Info("Попытка создания новой заявки");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PostAsJsonAsync(
                        "requests", model);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info("Новая заявка успешно создана");

                    return true;
                }

                LogHttpError(
                    "Создание заявки",
                    (int)response.StatusCode);

                return false;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка создания заявки: {ex.GetType().Name}");

                throw;
            }
        }

        // Изменение статуса и результата ремонта
        public async Task<bool> UpdateRequestAsync(
            int id, UpdateRequestModel model)
        {
            Logger.Info(
                $"Попытка изменения заявки №{id}");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PutAsJsonAsync(
                        $"requests/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info(
                        $"Заявка №{id} успешно обновлена. " +
                        $"ID статуса: {model.StatusId}");

                    if (!string.IsNullOrWhiteSpace(model.Result))
                    {
                        Logger.Info(
                            $"Сохранён результат ремонта заявки №{id}");
                    }

                    return true;
                }

                LogHttpError(
                    $"Изменение заявки №{id}",
                    (int)response.StatusCode);

                return false;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка изменения заявки №{id}: " +
                    $"{ex.GetType().Name}");

                throw;
            }
        }

        // Логирование ошибок REST API
        private void LogHttpError(string operation, int code)
        {
            switch (code)
            {
                case 400:
                    Logger.Warning(
                        $"{operation}. Некорректные данные. HTTP 400");
                    break;

                case 401:
                    Logger.Warning(
                        $"{operation}. Требуется авторизация. HTTP 401");
                    break;

                case 403:
                    Logger.Warning(
                        $"{operation}. Доступ запрещён. HTTP 403");
                    break;

                case 404:
                    Logger.Warning(
                        $"{operation}. Ресурс не найден. HTTP 404");
                    break;

                case 500:
                    Logger.Error(
                        $"{operation}. Внутренняя ошибка сервера. HTTP 500");
                    break;

                default:
                    if (code >= 400 && code < 500)
                    {
                        Logger.Warning($"{operation}. HTTP {code}");
                    }
                    else
                    {
                        Logger.Error($"{operation}. HTTP {code}");
                    }
                    break;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;
using System.Linq;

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

                if (requests.Count > 0)
                {
                    EquipmentContext equipmentContext =
                        new EquipmentContext();

                    try
                    {
                        // Получение оборудования
                        var equipment =
                            await equipmentContext.GetEquipmentAsync();

                        // Формирование словаря оборудования
                        var equipmentDictionary = equipment
                            .GroupBy(x => x.Id)
                            .ToDictionary(
                                x => x.Key,
                                x => x.First());

                        // Связывание заявок с оборудованием
                        foreach (var request in requests)
                        {
                            if (equipmentDictionary.TryGetValue(
                                request.EquipmentId,
                                out var item))
                            {
                                request.Equipment = item;
                            }
                        }

                        Logger.Info(
                            "Оборудование добавлено к заявкам");

                        try
                        {
                            // Получение списка аудиторий
                            var rooms =
                                await equipmentContext.GetRoomsAsync();

                            // Формирование словаря аудиторий
                            var roomsDictionary = rooms
                                .GroupBy(x => x.Id)
                                .ToDictionary(
                                    x => x.Key,
                                    x => x.First().Name);

                            // Определение аудитории оборудования
                            foreach (var request in requests)
                            {
                                var item = request.Equipment;

                                if (item != null &&
                                    item.CurrentRoomId.HasValue)
                                {
                                    if (roomsDictionary.TryGetValue(
                                        item.CurrentRoomId.Value,
                                        out var roomName)
                                        && !string.IsNullOrWhiteSpace(roomName))
                                    {
                                        item.CurrentRoomNumber = roomName;
                                    }
                                }
                            }

                            Logger.Info(
                                "Аудитории успешно сопоставлены с заявками");
                        }
                        catch (Exception ex)
                        {
                            Logger.ApiError(
                                "Получение аудиторий для заявок", ex);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.ApiError(
                            "Получение оборудования для заявок", ex);

                        Logger.Info(
                            "Заявки отображаются по идентификаторам оборудования");
                    }
                }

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

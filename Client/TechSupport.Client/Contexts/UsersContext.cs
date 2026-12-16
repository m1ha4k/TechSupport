using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class UsersContext
    {
        // Получение текущего пользователя
        public async Task<UserModel?> GetCurrentUserAsync()
        {
            Logger.Info("Загрузка данных текущего пользователя");

            try
            {
                var user = await ApiContext.Client
                    .GetFromJsonAsync<UserModel>("users/me");

                if (user == null)
                {
                    Logger.Warning(
                        "Данные текущего пользователя не получены");

                    return null;
                }

                Logger.Info(
                    "Данные текущего пользователя успешно загружены");

                return user;
            }
            catch (Exception ex)
            {
                Logger.ApiError(
                    "Получение текущего пользователя", ex);

                throw;
            }
        }

        // Получение списка пользователей
        public async Task<List<UserModel>?> GetUsersAsync()
        {
            Logger.Info("Загрузка списка пользователей");

            try
            {
                var users = await ApiContext.Client
                    .GetFromJsonAsync<List<UserModel>>("users");

                if (users == null || users.Count == 0)
                {
                    Logger.Warning(
                        "Список пользователей пуст");
                }
                else
                {
                    Logger.Info(
                        $"Список пользователей загружен. " +
                        $"Количество: {users.Count}");
                }

                return users;
            }
            catch (Exception ex)
            {
                Logger.ApiError(
                    "Получение списка пользователей", ex);

                throw;
            }
        }

        // Получение пользователя по идентификатору
        public async Task<UserModel?> GetUserByIdAsync(int id)
        {
            Logger.Info(
                $"Загрузка данных пользователя с ID {id}");

            try
            {
                var user = await ApiContext.Client
                    .GetFromJsonAsync<UserModel>($"users/{id}");

                if (user == null)
                {
                    Logger.Warning(
                        $"Данные пользователя с ID {id} не получены");

                    return null;
                }

                Logger.Info(
                    $"Данные пользователя с ID {id} успешно загружены");

                return user;
            }
            catch (Exception ex)
            {
                Logger.ApiError(
                    $"Получение пользователя с ID {id}", ex);

                throw;
            }
        }
    }
}

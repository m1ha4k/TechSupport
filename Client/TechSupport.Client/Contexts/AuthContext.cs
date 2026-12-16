using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;
using TechSupport.Client.Services;

namespace TechSupport.Client.Contexts
{
    public class AuthContext
    {
        // Авторизация пользователя
        public async Task<AuthResponseModel?> LoginAsync(
            LoginModel model)
        {
            Logger.Info("Попытка авторизации пользователя");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PostAsJsonAsync(
                        "auth/login", model);

                if (response.IsSuccessStatusCode)
                {
                    var user = await response.Content
                        .ReadFromJsonAsync<AuthResponseModel>();

                    if (user == null ||
                        string.IsNullOrWhiteSpace(user.Token))
                    {
                        throw new InvalidOperationException(
                            "Некорректный ответ сервера");
                    }

                    Logger.Info(
                        $"Успешная авторизация. Роль: {user.Role}");

                    return user;
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Logger.Warning(
                        "Неверный логин или пароль");

                    return null;
                }

                response.EnsureSuccessStatusCode();

                return null;
            }
            catch (HttpRequestException ex)
            {
                Logger.Error(
                    $"Ошибка авторизации. HTTP: " +
                    $"{ex.StatusCode?.ToString() ?? "Нет соединения"}");

                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка авторизации: {ex.GetType().Name}");

                throw;
            }
        }

        // Регистрация пользователя
        public async Task<bool> RegisterAsync(
            RegisterModel model)
        {
            Logger.Info("Попытка регистрации пользователя");

            try
            {
                using HttpResponseMessage response =
                    await ApiContext.Client.PostAsJsonAsync(
                        "auth/register", model);

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info(
                        "Пользователь успешно зарегистрирован");

                    return true;
                }

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    Logger.Warning(
                        "Пользователь с таким логином уже существует");

                    return false;
                }

                response.EnsureSuccessStatusCode();

                return false;
            }
            catch (HttpRequestException ex)
            {
                Logger.Error(
                    $"Ошибка регистрации. HTTP: " +
                    $"{ex.StatusCode?.ToString() ?? "Нет соединения"}");

                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(
                    $"Ошибка регистрации: {ex.GetType().Name}");

                throw;
            }
        }
    }
}

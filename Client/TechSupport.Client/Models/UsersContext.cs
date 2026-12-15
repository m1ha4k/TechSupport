using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;

namespace TechSupport.Client.Contexts
{
    public class UsersContext
    {
        // Получение текущего пользователя
        public async Task<UserModel?> GetCurrentUserAsync()
        {
            return await ApiContext.Client
                .GetFromJsonAsync<UserModel>("users/me");
        }

        // Получение списка пользователей
        public async Task<List<UserModel>?> GetUsersAsync()
        {
            return await ApiContext.Client
                .GetFromJsonAsync<List<UserModel>>("users");
        }

        // Получение пользователя по идентификатору
        public async Task<UserModel?> GetUserByIdAsync(int id)
        {
            return await ApiContext.Client
                .GetFromJsonAsync<UserModel>($"users/{id}");
        }
    }
}
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TechSupport.Client.Models;

namespace TechSupport.Client.Contexts
{
    public class AuthContext
    {
        // Авторизация пользователя
        public async Task<AuthResponseModel?> LoginAsync(
            LoginModel model)
        {
            HttpResponseMessage response =
                await ApiContext.Client.PostAsJsonAsync(
                    "auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content
                    .ReadFromJsonAsync<AuthResponseModel>();
            }

            return null;
        }

        // Регистрация пользователя
        public async Task<bool> RegisterAsync(
            RegisterModel model)
        {
            HttpResponseMessage response =
                await ApiContext.Client.PostAsJsonAsync(
                    "auth/register", model);

            return response.IsSuccessStatusCode;
        }
    }
}
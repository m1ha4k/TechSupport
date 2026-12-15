using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace TechSupport.Client.Contexts
{
    public static class ApiContext
    {
        public static HttpClient Client = new HttpClient()
        {
            BaseAddress = new Uri("https://localhost:7277/api/")
        };

        // Установка токена авторизации
        public static void SetToken(string token)
        {
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // Удаление токена при выходе
        public static void ClearToken()
        {
            Client.DefaultRequestHeaders.Authorization = null;
        }
    }
}
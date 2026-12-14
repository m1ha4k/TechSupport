using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using TechSupport.Server.Models.GigaChat;

namespace TechSupport.Server.Services
{
    public class GigaChatService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _client;

        public GigaChatService(
    IConfiguration configuration,
    IWebHostEnvironment environment)
        {
            _configuration = configuration;

            HttpClientHandler handler = new HttpClientHandler();

            if (environment.IsDevelopment())
            {
                handler.ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            _client = new HttpClient(handler);
        }

        // Создание уникального идентификатора запроса
        public string GetRqUID()
        {
            return Guid.NewGuid().ToString();
        }

        // Получение токена доступа
        public async Task<string> GetToken()
        {
            string url = _configuration["GigaChat:OAuthUrl"]!;
            string key = _configuration["GigaChat:AuthorizationKey"]!;
            string scope = _configuration["GigaChat:Scope"]!;

            HttpRequestMessage request =
                new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Add("RqUID", GetRqUID());

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", key);

            request.Content = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    { "scope", scope }
                });

            HttpResponseMessage response =
                await _client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            string content =
                await response.Content.ReadAsStringAsync();

            ResponseToken token =
                JsonConvert.DeserializeObject<ResponseToken>(content)!;

            return token.access_token;
        }

        // Получение списка доступных моделей
        public async Task<ModelsResponse> GetModels(string token)
        {
            string url =
                _configuration["GigaChat:BaseUrl"] + "/models";

            HttpRequestMessage request =
                new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response =
                await _client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            string content =
                await response.Content.ReadAsStringAsync();

            return JsonConvert
                .DeserializeObject<ModelsResponse>(content)!;
        }

        // Получение рекомендаций по неисправности
        public async Task<string> GetAnswer(string problem)
        {
            string token = await GetToken();

            string url = _configuration["GigaChat:BaseUrl"]
                + "/chat/completions";

            Request data = new Request
            {
                model = _configuration["GigaChat:Model"]!,
                stream = false,
                repetition_penalty = 1,

                messages = new List<Request.Message>
                {
                    new Request.Message
                    {
                        role = "system",
                        content =
                            "Ты специалист технической поддержки. " +
                            "Определи возможные причины неисправности " +
                            "компьютерного оборудования. " +
                            "Предложи безопасные пошаговые способы " +
                            "устранения проблемы. " +
                            "Не предлагай разбирать оборудование " +
                            "или выполнять опасные действия. " +
                            "Если проблему нельзя решить самостоятельно, " +
                            "предложи обратиться к системному администратору."
                    },

                    new Request.Message
                    {
                        role = "user",
                        content = problem
                    }
                }
            };

            string json = JsonConvert.SerializeObject(data);

            HttpRequestMessage request =
                new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response =
                await _client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            string content =
                await response.Content.ReadAsStringAsync();

            ResponseMessage result =
                JsonConvert.DeserializeObject<ResponseMessage>(content)!;

            return result.choices[0].message.content;
        }
    }
}
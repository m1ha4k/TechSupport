using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TechSupport.Server.DTOs;

namespace TechSupport.Server.Services
{
    public class EquipmentService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EquipmentService> _logger;

        public EquipmentService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<EquipmentService> logger)
        {
            _httpClient =
                httpClientFactory.CreateClient("Equipment");

            _httpClient.Timeout = TimeSpan.FromSeconds(10);

            _configuration = configuration;
            _logger = logger;
        }

        // Получение списка оборудования
        public async Task<List<EquipmentDto>> GetAllAsync()
        {
            try
            {
                string? url = _configuration["Equipment:Url"];

                if (string.IsNullOrWhiteSpace(url))
                {
                    _logger.LogWarning(
                        "Не указан адрес системы учёта оборудования");

                    throw new InvalidOperationException(
                        "Адрес системы учёта оборудования не настроен");
                }

                _logger.LogInformation(
                    "Получение списка оборудования");

                using HttpResponseMessage response =
                    await _httpClient.GetAsync(url);

                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return new List<EquipmentDto>();
                }

                response.EnsureSuccessStatusCode();

                var equipment = await response.Content
                    .ReadFromJsonAsync<List<EquipmentDto>>();

                _logger.LogInformation(
                    "Получено единиц оборудования: {Count}",
                    equipment?.Count ?? 0);

                return equipment ?? new List<EquipmentDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Ошибка подключения к системе учёта оборудования");

                throw;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex,
                    "Превышено время ожидания ответа сервера");

                throw;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex,
                    "Ошибка обработки данных оборудования");

                throw;
            }
        }

        // Получение оборудования по идентификатору
        public async Task<EquipmentDto?> GetByIdAsync(uint id)
        {
            try
            {
                string? url = _configuration["Equipment:Url"];

                if (string.IsNullOrWhiteSpace(url))
                {
                    throw new InvalidOperationException(
                        "Адрес системы учёта оборудования не настроен");
                }

                _logger.LogInformation(
                    "Получение оборудования с ID {Id}", id);

                using HttpResponseMessage response =
                    await _httpClient.GetAsync(
                        $"{url.TrimEnd('/')}/{id}");

                if (response.StatusCode == HttpStatusCode.NotFound ||
                    response.StatusCode == HttpStatusCode.NoContent)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                return await response.Content
                    .ReadFromJsonAsync<EquipmentDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка получения оборудования с ID {Id}", id);

                throw;
            }
        }
    }
}
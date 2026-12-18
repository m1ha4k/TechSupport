using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TechSupport.Server.DTOs;
using TechSupport.Server.Services;

namespace TechSupport.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EquipmentController : ControllerBase
    {
        private readonly EquipmentService _equipmentService;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(
            EquipmentService equipmentService,
            ILogger<EquipmentController> logger)
        {
            _equipmentService = equipmentService;
            _logger = logger;
        }

        // Получение списка аудиторий
        [HttpGet("rooms")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(502)]
        [ProducesResponseType(503)]
        [ProducesResponseType(504)]
        public async Task<ActionResult<List<RoomDto>>> GetRooms()
        {
            try
            {
                _logger.LogInformation(
                    "Запрос списка аудиторий");

                var rooms =
                    await _equipmentService.GetRoomsAsync();

                return Ok(rooms);
            }
            catch (InvalidOperationException)
            {
                return StatusCode(503,
                    "Получение аудиторий не настроено");
            }
            catch (HttpRequestException)
            {
                return StatusCode(502,
                    "Ошибка подключения к системе учёта оборудования");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504,
                    "Превышено время ожидания ответа сервера");
            }
            catch (JsonException)
            {
                return StatusCode(502,
                    "Ошибка обработки данных аудиторий");
            }
        }


        // Получение списка оборудования
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(502)]
        [ProducesResponseType(503)]
        [ProducesResponseType(504)]
        public async Task<ActionResult<List<EquipmentDto>>> GetAll()
        {
            try
            {
                _logger.LogInformation(
                    "Запрос списка оборудования");

                var equipment =
                    await _equipmentService.GetAllAsync();

                return Ok(equipment);
            }
            catch (InvalidOperationException)
            {
                return StatusCode(503,
                    "Система учёта оборудования не настроена");
            }
            catch (HttpRequestException)
            {
                return StatusCode(502,
                    "Ошибка подключения к системе учёта оборудования");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504,
                    "Превышено время ожидания ответа сервера");
            }
            catch (JsonException)
            {
                return StatusCode(502,
                    "Ошибка обработки данных оборудования");
            }
        }

        // Получение оборудования по идентификатору
        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        [ProducesResponseType(502)]
        [ProducesResponseType(503)]
        [ProducesResponseType(504)]
        public async Task<ActionResult<EquipmentDto>> GetById(uint id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest(
                        "Некорректный идентификатор оборудования");
                }

                _logger.LogInformation(
                    "Запрос оборудования с ID {Id}", id);

                var equipment =
                    await _equipmentService.GetByIdAsync(id);

                if (equipment == null)
                {
                    return NotFound("Оборудование не найдено");
                }

                return Ok(equipment);
            }
            catch (InvalidOperationException)
            {
                return StatusCode(503,
                    "Система учёта оборудования не настроена");
            }
            catch (HttpRequestException)
            {
                return StatusCode(502,
                    "Ошибка подключения к системе учёта оборудования");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504,
                    "Превышено время ожидания ответа сервера");
            }
            catch (JsonException)
            {
                return StatusCode(502,
                    "Ошибка обработки данных оборудования");
            }
        }
    }
}
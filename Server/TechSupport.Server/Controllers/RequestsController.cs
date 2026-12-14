using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechSupport.Server.Data;
using TechSupport.Server.DTOs;
using TechSupport.Server.Models;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/requests")]
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly AppDbContext _context;

        public RequestsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение списка заявок
        /// </summary>
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult GetRequests()
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var requests = _context.Requests.AsQueryable();

                // Сотрудник видит только свои заявки
                if (!User.IsInRole("Администратор"))
                {
                    requests = requests.Where(
                        x => x.UserId == userId);
                }

                var result = requests
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new
                    {
                        x.Id,
                        x.EquipmentId,
                        x.Title,
                        x.Description,
                        x.StatusId,
                        Status = x.Status.Name,
                        Employee = x.User.FullName,
                        Administrator = x.Admin == null
                            ? null : x.Admin.FullName,
                        x.AiConsultationId,
                        AiConsultation = x.AiConsultation == null ? null : new
                        {
                            x.AiConsultation.Id,
                            x.AiConsultation.Problem,
                            x.AiConsultation.Recommendations,
                            x.AiConsultation.AttemptedActions,
                            x.AiConsultation.IsSolved
                        },
                        x.Result,
                        x.CreatedAt,
                        x.ClosedAt
                    })
                    .ToList();

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка получения заявок");
            }
        }

        /// <summary>
        /// Получение заявки по идентификатору
        /// </summary>
        [HttpGet]
        [Route("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public ActionResult GetRequest(int id)
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var request = _context.Requests
                    .Where(x => x.Id == id)
                    .Select(x => new
                    {
                        x.Id,
                        x.UserId,
                        x.EquipmentId,
                        x.Title,
                        x.Description,
                        x.StatusId,
                        Status = x.Status.Name,
                        Employee = x.User.FullName,
                        Administrator = x.Admin == null
                            ? null : x.Admin.FullName,
                        x.AiConsultationId,
                        x.Result,
                        x.CreatedAt,
                        x.ClosedAt
                    })
                    .FirstOrDefault();

                if (request == null)
                {
                    return NotFound("Заявка не найдена");
                }

                if (!User.IsInRole("Администратор")
                    && request.UserId != userId)
                {
                    return Forbid();
                }

                return Ok(request);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка получения заявки");
            }
        }

        /// <summary>
        /// Создание заявки на ремонт
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Сотрудник")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public ActionResult CreateRequest(
            [FromBody] CreateRequestDto requestDto)
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                // Проверка консультации искусственного интеллекта
                if (requestDto.AiConsultationId != null)
                {
                    var consultation = _context.AiConsultations
                        .FirstOrDefault(x =>
                            x.Id == requestDto.AiConsultationId
                            && x.UserId == userId
                            && !x.IsSolved);

                    if (consultation == null)
                    {
                        return BadRequest(
                            "Консультация недоступна");
                    }

                    bool exists = _context.Requests.Any(x =>
                        x.AiConsultationId ==
                        requestDto.AiConsultationId);

                    if (exists)
                    {
                        return BadRequest(
                            "По данной консультации уже создана заявка");
                    }
                }

                var request = new Request
                {
                    EquipmentId = requestDto.EquipmentId,
                    UserId = userId,
                    StatusId = 1,
                    Title = requestDto.Title,
                    Description = requestDto.Description,
                    AiConsultationId = requestDto.AiConsultationId,
                    CreatedAt = DateTime.Now
                };

                _context.Requests.Add(request);
                _context.SaveChanges();

                return StatusCode(201, new
                {
                    request.Id,
                    Message = "Заявка успешно создана"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка создания заявки");
            }
        }

        /// <summary>
        /// Изменение статуса и результата ремонта
        /// </summary>
        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "Администратор")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public ActionResult UpdateRequest(
            int id, [FromBody] UpdateRequestDto requestDto)
        {
            try
            {
                int adminId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var request = _context.Requests
                    .FirstOrDefault(x => x.Id == id);

                if (request == null)
                {
                    return NotFound("Заявка не найдена");
                }

                var status = _context.RequestStatuses
                    .FirstOrDefault(x =>
                        x.Id == requestDto.StatusId);

                if (status == null)
                {
                    return BadRequest("Статус не найден");
                }

                // Для завершения заявки необходим результат
                if ((requestDto.StatusId == 3 ||
                     requestDto.StatusId == 4) &&
                    string.IsNullOrWhiteSpace(requestDto.Result))
                {
                    return BadRequest(
                        "Необходимо указать результат");
                }

                request.StatusId = requestDto.StatusId;
                request.AdminId = adminId;
                request.Result = requestDto.Result;

                // Установка даты закрытия заявки
                if (requestDto.StatusId == 3 ||
                    requestDto.StatusId == 4)
                {
                    request.ClosedAt ??= DateTime.Now;
                }
                else
                {
                    request.ClosedAt = null;
                }

                _context.SaveChanges();

                return Ok(new
                {
                    request.Id,
                    Status = status.Name,
                    Message = "Заявка успешно обновлена"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка обновления заявки");
            }
        }
    }
}
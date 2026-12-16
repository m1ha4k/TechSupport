using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechSupport.Server.Data;
using TechSupport.Server.DTOs;
using TechSupport.Server.Models;
using TechSupport.Server.Services;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/ai")]
    [Authorize(Roles = "Сотрудник")]
    public class AiController : Controller
    {
        private readonly AppDbContext _context;
        private readonly GigaChatService _gigaChat;

        public AiController(
            AppDbContext context,
            GigaChatService gigaChat)
        {
            _context = context;
            _gigaChat = gigaChat;
        }

        // Получение консультации
        [HttpPost("consultations")]
        public async Task<IActionResult> CreateConsultation(
            [FromBody] CreateConsultationDto dto)
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(
                        ClaimTypes.NameIdentifier)!);

                string answer =
                    await _gigaChat.GetAnswer(dto.Problem);

                AiConsultation consultation = new AiConsultation
                {
                    UserId = userId,
                    Problem = dto.Problem,
                    Recommendations = answer,
                    IsSolved = false,
                    CreatedAt = DateTime.Now
                };

                _context.AiConsultations.Add(consultation);

                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    consultation.Id,
                    consultation.Problem,
                    consultation.Recommendations,
                    consultation.IsSolved,
                    consultation.CreatedAt
                });
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("ОШИБКА GIGACHAT:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
                Console.WriteLine(ex.StatusCode);

                return StatusCode(502, new
                {
                    Message = "Не удалось получить ответ GigaChat"
                });
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Ошибка получения консультации"
                });
            }
        }

        // Получение списка консультаций сотрудника
        [HttpGet("consultations")]
        public async Task<IActionResult> GetConsultations()
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(
                        ClaimTypes.NameIdentifier)!);

                var consultations = await _context.AiConsultations
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new
                    {
                        x.Id,
                        x.Problem,
                        x.Recommendations,
                        x.AttemptedActions,
                        x.IsSolved,
                        x.CreatedAt
                    })
                    .ToListAsync();

                return Ok(consultations);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Ошибка получения консультаций"
                });
            }
        }

        // Сохранение выполненных действий
        [HttpPut("consultations/{id:int}")]
        public async Task<IActionResult> UpdateConsultation(
            int id,
            [FromBody] UpdateConsultationDto dto)
        {
            try
            {
                int userId = int.Parse(
                    User.FindFirstValue(
                        ClaimTypes.NameIdentifier)!);

                var consultation = await _context.AiConsultations
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (consultation == null)
                {
                    return NotFound(new
                    {
                        Message = "Консультация не найдена"
                    });
                }

                if (consultation.UserId != userId)
                {
                    return Forbid();
                }

                bool requestExists = await _context.Requests
                    .AnyAsync(x => x.AiConsultationId == id);

                if (requestExists)
                {
                    return Conflict(new
                    {
                        Message = "На основе консультации уже создана заявка"
                    });
                }

                consultation.AttemptedActions = dto.AttemptedActions;
                consultation.IsSolved = dto.IsSolved;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    consultation.Id,
                    consultation.AttemptedActions,
                    consultation.IsSolved,
                    Message = "Консультация обновлена"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Ошибка обновления консультации"
                });
            }
        }
    }
}
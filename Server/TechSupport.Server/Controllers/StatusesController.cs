using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSupport.Server.Data;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/statuses")]
    [Authorize]
    public class StatusesController : Controller
    {
        private readonly AppDbContext _context;

        public StatusesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение списка статусов заявок
        /// </summary>
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult GetStatuses()
        {
            try
            {
                var statuses = _context.RequestStatuses
                    .OrderBy(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name
                    })
                    .ToList();

                return Ok(statuses);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка сервера");
            }
        }
    }
}
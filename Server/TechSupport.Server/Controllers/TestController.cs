using Microsoft.AspNetCore.Mvc;
using TechSupport.Server.Data;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (await _context.Database.CanConnectAsync())
            {
                return Ok("Подключение к MySQL успешно");
            }

            return StatusCode(500, "Ошибка подключения к MySQL");
        }
    }
}

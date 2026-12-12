using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechSupport.Server.Data;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение данных текущего пользователя
        /// </summary>
        [Route("me")]
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public ActionResult GetCurrentUser()
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (!int.TryParse(userId, out int id))
                {
                    return Unauthorized();
                }

                var user = _context.Users
                    .Include(x => x.Role)
                    .FirstOrDefault(x => x.Id == id);

                if (user == null)
                {
                    return NotFound("Пользователь не найден");
                }

                return Ok(new
                {
                    user.Id,
                    user.FullName,
                    user.Login,
                    Role = user.Role.Name
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка сервера");
            }
        }

        /// <summary>
        /// Получение списка пользователей
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Администратор")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public ActionResult GetUsers()
        {
            try
            {
                var users = _context.Users
                    .OrderBy(x => x.FullName)
                    .Select(x => new
                    {
                        x.Id,
                        x.FullName,
                        x.Login,
                        Role = x.Role.Name
                    })
                    .ToList();

                return Ok(users);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка сервера");
            }
        }

        /// <summary>
        /// Получение пользователя по идентификатору
        /// </summary>
        [Route("{id}")]
        [HttpGet]
        [Authorize(Roles = "Администратор")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public ActionResult GetUser(int id)
        {
            try
            {
                var user = _context.Users
                    .Include(x => x.Role)
                    .FirstOrDefault(x => x.Id == id);

                if (user == null)
                {
                    return NotFound("Пользователь не найден");
                }

                return Ok(new
                {
                    user.Id,
                    user.FullName,
                    user.Login,
                    Role = user.Role.Name
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка сервера");
            }
        }
    }
}

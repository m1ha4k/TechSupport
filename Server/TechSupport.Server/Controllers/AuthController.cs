using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TechSupport.Server.Data;
using TechSupport.Server.DTOs;
using TechSupport.Server.Models;
using TechSupport.Server.Security;
using TechSupport.Server.Services;

namespace TechSupport.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context,
            JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Регистрация сотрудника
        /// </summary>
        /// <remarks>
        /// Метод осуществляет регистрацию нового пользователя
        /// </remarks>
        /// <response code="201">Успешная регистрация</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="409">Логин уже занят</response>
        /// <response code="500">Ошибка сервера</response>
        [Route("register")]
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public ActionResult RegIn([FromBody] RegisterDto userDto)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(
                    x => x.Login == userDto.Login);

                if (user != null)
                {
                    return Conflict("Такой пользователь уже существует");
                }

                var newUser = new User
                {
                    FullName = userDto.FullName,
                    Login = userDto.Login,
                    PasswordHash = PasswordHelper.HashPassword(
                        userDto.Password),
                    RoleId = 1
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                return StatusCode(201, new
                {
                    newUser.Id,
                    newUser.FullName,
                    newUser.Login,
                    Message = "Регистрация прошла успешно"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при регистрации");
            }
        }

        /// <summary>
        /// Авторизация пользователя
        /// </summary>
        /// <remarks>
        /// Метод проверяет данные пользователя и выдаёт JWT-токен
        /// </remarks>
        /// <response code="200">Успешная авторизация</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="401">Неверный логин или пароль</response>
        /// <response code="500">Ошибка сервера</response>
        [Route("login")]
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public ActionResult LogIn([FromBody] LoginDto loginDto)
        {
            try
            {
                var user = _context.Users
                    .Include(x => x.Role)
                    .FirstOrDefault(x => x.Login == loginDto.Login);

                if (user == null)
                {
                    return Unauthorized("Неверный логин или пароль");
                }

                if (!PasswordHelper.VerifyPassword(
                    loginDto.Password, user.PasswordHash))
                {
                    return Unauthorized("Неверный логин или пароль");
                }

                string token = _jwtService.GenerateToken(
                    user.Id, user.Login, user.Role.Name);

                return Ok(new AuthResponseDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Role = user.Role.Name,
                    Token = token
                });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при авторизации");
            }
        }
    }
}

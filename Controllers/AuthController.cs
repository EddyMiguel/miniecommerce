using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEcommerce.Data;
using MiniEcommerce.Models;
using MiniEcommerce.ViewModels;

namespace MiniEcommerce.Controllers
{
    [Route("auth")]
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public AuthController(ApplicationDbContext context, ILogger<AuthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "El email ya está registrado");
                    return View(model);
                }

                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password)
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("UserRole", user.Role);

                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            _logger.LogInformation("=== INICIO DE LOGIN ===");
            _logger.LogInformation($"Email ingresado: {model.Email}");
            _logger.LogInformation($"Password ingresado: {model.Password}");

            if (ModelState.IsValid)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email);

                _logger.LogInformation($"Usuario encontrado: {user != null}");

                if (user != null)
                {
                    _logger.LogInformation($"Usuario ID: {user.Id}");
                    _logger.LogInformation($"Username: {user.Username}");
                    _logger.LogInformation($"Email: {user.Email}");
                    _logger.LogInformation($"Rol: {user.Role}");
                    _logger.LogInformation($"Hash en BD: {user.PasswordHash}");
                    _logger.LogInformation($"Longitud del hash: {user.PasswordHash?.Length}");
                    _logger.LogInformation($"Es hash BCrypt: {user.PasswordHash?.StartsWith("$2")}");

                    try
                    {
                        var isPasswordValid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);
                        _logger.LogInformation($"Password válido: {isPasswordValid}");

                        if (isPasswordValid)
                        {
                            HttpContext.Session.SetInt32("UserId", user.Id);
                            HttpContext.Session.SetString("Username", user.Username);
                            HttpContext.Session.SetString("UserRole", user.Role);

                            _logger.LogInformation("✅ LOGIN EXITOSO - Sesión iniciada");
                            _logger.LogInformation($"User ID en sesión: {HttpContext.Session.GetInt32("UserId")}");

                            return RedirectToAction("Index", "Home");
                        }
                        else
                        {
                            _logger.LogWarning("❌ Password incorrecto");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"❌ ERROR en BCrypt.Verify: {ex.Message}");
                        _logger.LogError($"Stack trace: {ex.StackTrace}");
                    }
                }
                else
                {
                    _logger.LogWarning("❌ Usuario no encontrado en la base de datos");
                }

                ModelState.AddModelError("", "Credenciales inválidas");
            }
            else
            {
                _logger.LogWarning("❌ ModelState no es válido");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning($"Error de validación: {error.ErrorMessage}");
                }
            }

            _logger.LogInformation("=== FIN DE LOGIN ===");
            return View(model);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _logger.LogInformation("🔒 Cerrando sesión");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet("debug-session")]
        public IActionResult DebugSession()
        {
            var sessionInfo = new
            {
                UserId = HttpContext.Session.GetInt32("UserId"),
                Username = HttpContext.Session.GetString("Username"),
                UserRole = HttpContext.Session.GetString("UserRole"),
                SessionId = HttpContext.Session.Id
            };

            _logger.LogInformation($"🔍 Debug Session: {System.Text.Json.JsonSerializer.Serialize(sessionInfo)}");

            return Json(sessionInfo);
        }
    }
}
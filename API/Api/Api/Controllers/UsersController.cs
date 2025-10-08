using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public UsersController(TehnicalShopContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] RegisterDto model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Логин и пароль обязательны");

            if (model.Password.Length < 6 || !model.Password.Any(ch => !char.IsLetterOrDigit(ch)))
                return BadRequest("Пароль должен быть не менее 6 символов и содержать хотя бы один специальный символ.");

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                return Conflict("Пользователь с такой почтой уже существует");

            if (string.IsNullOrWhiteSpace(model.Surname))
                return BadRequest("Фамилия обязательна.");
            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Имя обязательно.");

            var user = new User
            {
                Surname = model.Surname,
                Name = model.Name,
                MiddleName = model.MiddleName,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                RoleId = 3
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(user);
        }


        [HttpPost("authenticate")]
        public async Task<ActionResult<User>> Authenticate([FromBody] LoginDto login)
        {
            if (string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                return BadRequest("Email и пароль обязательны.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == login.Email);
            if (user == null)
                return Unauthorized("Неверный email или пароль.");

            // Сравниваем хэши пароля
            if (user.PasswordHash != HashPassword(login.Password))
                return Unauthorized("Неверный email или пароль.");

            return Ok(user);
        }


        // Проверка на существующий email
        [HttpGet("check-email")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == email);
            return Ok(exists);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashBytes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound();
            return Ok(user);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Name = dto.Name;
            user.Surname = dto.Surname;
            user.MiddleName = dto.MiddleName;
            user.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.Password))
                user.PasswordHash = HashPassword(dto.Password);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest("Ошибка при обновлении пользователя: " + ex.Message);
            }

            return NoContent();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound("Пользователь не найден");

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            user.ResetToken = token;
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            await _context.SaveChangesAsync();

            var resetLink = $"http://localhost:5275/Account/ResetPassword?token={Uri.EscapeDataString(token)}";

            await SendEmailAsync(user.Email, "Восстановление пароля", $"Перейдите по ссылке для сброса пароля: {resetLink}");

            return Ok("Ссылка на восстановление отправлена");
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash));
            user.PasswordHash = Convert.ToBase64String(hashBytes);

            _context.Users.Add(user);
            await _context.SaveChangesAsync(); // IdUser будет заполнен

            return CreatedAtAction(nameof(GetUser), new { id = user.IdUser }, user);
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetDto)
        {
            if (string.IsNullOrEmpty(resetDto.Token) || string.IsNullOrEmpty(resetDto.NewPassword))
                return BadRequest("Токен и новый пароль обязательны.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.ResetToken == resetDto.Token);
            if (user == null || user.ResetTokenExpiry < DateTime.UtcNow)
                return BadRequest("Недействительный или просроченный токен.");

            user.PasswordHash = HashPassword(resetDto.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _context.SaveChangesAsync();

            return Ok("Пароль успешно обновлен.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.Role) // если нужно сразу подгружать роли
                .ToListAsync();
            return Ok(users);
        }

        public class ResetPasswordDto
        {
            public string Token { get; set; }
            public string NewPassword { get; set; }
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("ekaterinazavdv@gmail.com", "pnoe utmi uwvb pbre"),
                EnableSsl = true,
            };

            var mail = new MailMessage("ekaterinazavdv@gmail.com", to, subject, body);
            mail.IsBodyHtml = true;
            await client.SendMailAsync(mail);

        }

        public class LoginDto
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class UpdateUserDto
        {
            public string Name { get; set; } = null!;
            public string Surname { get; set; } = null!;
            public string? MiddleName { get; set; }
            public string Email { get; set; } = null!;
            public string? Password { get; set; }
            public string? AvatarUrl { get; set; }
        }
        public class RegisterDto
        {
            public string Surname { get; set; } = null!;
            public string Name { get; set; } = null!;
            public string? MiddleName { get; set; }
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string ConfirmPassword { get; set; } = null!;
        }


    }

}

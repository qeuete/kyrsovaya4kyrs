using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Net.Mail;
using Magaz.Models;
using System.Net.Sockets;
using System.Net;
using Magaz.Helpers;

namespace Magaz.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        // GET: Авторизация
        [HttpGet]
        public IActionResult Autorization()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Autorization(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email и пароль обязательны.");
                return View();
            }

            var loginDto = new LoginDto { Email = email, Password = password };

            var response = await _httpClient.PostAsJsonAsync("/api/users/authenticate", loginDto);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Неверный email или пароль.");
                return View();
            }

            var user = await response.Content.ReadFromJsonAsync<User>();
            if (user == null)
            {
                ModelState.AddModelError("", "Ошибка при получении данных пользователя.");
                return View();
            }

            var roleResponse = await _httpClient.GetAsync($"/api/roles/{user.RoleId}");
            string roleName = "Пользователь";
            if (roleResponse.IsSuccessStatusCode)
            {
                var role = await roleResponse.Content.ReadFromJsonAsync<Role>();
                if (role != null)
                    roleName = role.NameRole;
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
        new Claim(ClaimTypes.Role, roleName)
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }


        // Регистрация
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/users/register", model);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Ошибка регистрации: {error}");
                    return View(model);
                }

                return RedirectToAction("Autorization");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка регистрации: {ex.Message}");
                return View(model);
            }
        }



        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Autorization");
        }

        // Восстановление пароля
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/users/forgot-password", email);
                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Ссылка на восстановление отправлена на вашу почту.";
                    ViewBag.IsSuccess = true;
                }
                else
                {
                    ViewBag.Message = "Пользователь не найден или произошла ошибка.";
                    ViewBag.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Ошибка при отправке запроса: " + ex.Message;
                ViewBag.IsSuccess = false;
            }

            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6 ||
                !newPassword.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                ViewBag.Message = "Пароль должен быть не менее 6 символов и содержать хотя бы один спец. символ.";
                ViewBag.Token = token;
                return View();
            }

            var payload = new { token, newPassword };
            var response = await _httpClient.PostAsJsonAsync("/api/users/reset-password", payload);

            ViewBag.Message = response.IsSuccessStatusCode
                ? "Пароль успешно обновлён."
                : "Ошибка сброса пароля. Возможно, токен недействителен или просрочен.";

            return View();
        }

        private bool IsEmailValid(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                string domain = addr.Host;

                var entry = Dns.GetHostEntry(domain);

                return entry.AddressList.Any(ip =>
                    ip.AddressFamily == AddressFamily.InterNetwork || ip.AddressFamily == AddressFamily.InterNetworkV6);
            }
            catch
            {
                return false;
            }
        }
        public async Task<IActionResult> Profile()
        {
            // Получаем данные пользователя по Id из Claims
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            var response = await _httpClient.GetAsync($"/api/users/{userId}");
            var user = await response.Content.ReadFromJsonAsync<User>();

            return View(user); // Возвращаем View из Views/Account/Profile.cshtml
        }
    }
}
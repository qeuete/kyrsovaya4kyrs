using Microsoft.AspNetCore.Mvc;
using Magaz.Models;
using System.Security.Claims;
using System.Net.Http.Json;

namespace Magaz.Controllers
{
    public class BasketController : Controller
    {
        private readonly HttpClient _httpClient;

        public BasketController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        public async Task<IActionResult> Cart()
        {
            try
            {
                var userEmail = User.FindFirstValue(ClaimTypes.Name);
                if (string.IsNullOrEmpty(userEmail))
                {
                    return RedirectToAction("Autorization", "Account");
                }

                var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userEmail}");
                if (!userResponse.IsSuccessStatusCode)
                {
                    return View(new List<CartItem>());
                }

                var user = await userResponse.Content.ReadFromJsonAsync<User>();
                if (user == null)
                    return View(new List<CartItem>());

                // Добавляем timeout для запроса
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var cartResponse = await _httpClient.GetAsync($"/api/CartItems/User/{user.IdUser}", cts.Token);

                if (!cartResponse.IsSuccessStatusCode)
                {
                    return View(new List<CartItem>());
                }

                var cartItems = await cartResponse.Content.ReadFromJsonAsync<List<CartItem>>();
                return View(cartItems ?? new List<CartItem>());
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                return View(new List<CartItem>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userEmail))
            {
                return Json(new { success = false, message = "Пользователь не авторизован" });
            }

            var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userEmail}");
            if (!userResponse.IsSuccessStatusCode)
            {
                return Json(new { success = false, message = "Пользователь не найден" });
            }

            var user = await userResponse.Content.ReadFromJsonAsync<User>();
            if (user == null)
            {
                return Json(new { success = false, message = "Пользователь не найден" });
            }

            var requestData = new { UserId = user.IdUser, ProductId = productId, Quantity = quantity };
            var response = await _httpClient.PostAsJsonAsync("/api/CartItems/AddToCart", requestData);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true, message = "Товар добавлен в корзину!" });
            }

            return Json(new { success = false, message = "Ошибка при добавлении в корзину" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            if (quantity <= 0)
            {
                return await RemoveFromCart(cartItemId);
            }

            var request = new { Quantity = quantity };
            var response = await _httpClient.PutAsJsonAsync($"/api/CartItems/UpdateQuantity/{cartItemId}", request);

            return response.IsSuccessStatusCode ? RedirectToAction("Cart") : RedirectToAction("Error", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var response = await _httpClient.DeleteAsync($"/api/CartItems/RemoveFromCart/{cartItemId}");
            return response.IsSuccessStatusCode ? RedirectToAction("Cart") : RedirectToAction("Error", "Home");
        }

        [HttpGet]
        public async Task<JsonResult> GetCartCount()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userEmail))
            {
                return Json(new { count = 0 });
            }

            var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userEmail}");
            if (!userResponse.IsSuccessStatusCode)
            {
                return Json(new { count = 0 });
            }

            var user = await userResponse.Content.ReadFromJsonAsync<User>();
            if (user == null)
            {
                return Json(new { count = 0 });
            }

            var cartResponse = await _httpClient.GetAsync($"/api/CartItems/User/{user.IdUser}");
            if (!cartResponse.IsSuccessStatusCode)
            {
                return Json(new { count = 0 });
            }

            var cartItems = await cartResponse.Content.ReadFromJsonAsync<List<CartItem>>();
            var totalCount = cartItems?.Sum(ci => ci.Quantity) ?? 0;

            return Json(new { count = totalCount });
        }

        // Модели для корзины
        public class CartItemDto
        {
            public int IdCartItem { get; set; }
            public int Quantity { get; set; }
            public int UserId { get; set; }
            public int ProductId { get; set; }
            public decimal Price { get; set; }
            public ProductDto? Product { get; set; }
        }

        public class ProductDto
        {
            public int IdProduct { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? ProductUrl { get; set; }
            public string? Brand { get; set; }
            public decimal Price { get; set; }
        }

    }
}
using Magaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace Magaz.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        public async Task<IActionResult> Checkout(int addressId)
        {
            var userLogin = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userLogin))
                return RedirectToAction("Autorization", "Account");

            // Получаем пользователя
            var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userLogin}");
            if (!userResponse.IsSuccessStatusCode)
                return RedirectToAction("Autorization", "Account");

            var user = await userResponse.Content.ReadFromJsonAsync<User>();
            if (user == null)
                return RedirectToAction("Autorization", "Account");

            // Получаем корзину
            var cartResponse = await _httpClient.GetAsync($"/api/CartItems/User/{user.IdUser}");
            if (!cartResponse.IsSuccessStatusCode)
                return RedirectToAction("Cart", "Basket");

            var cartItems = await cartResponse.Content.ReadFromJsonAsync<List<CartItem>>();
            if (cartItems == null || !cartItems.Any())
            {
                TempData["ErrorMessage"] = "Корзина пуста.";
                return RedirectToAction("Cart", "Basket");
            }

            // Рассчитываем общую сумму и формируем товары заказа
            decimal total = 0;
            var orderItems = new List<object>();

            foreach (var cartItem in cartItems)
            {
                var productResponse = await _httpClient.GetAsync($"/api/Products/{cartItem.ProductId}");
                if (!productResponse.IsSuccessStatusCode) continue;

                var product = await productResponse.Content.ReadFromJsonAsync<Product>();
                if (product == null) continue;

                orderItems.Add(new
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = product.Price
                });

                total += product.Price * cartItem.Quantity;
            }

            // Формируем заказ
            var orderDto = new
            {
                UserId = user.IdUser,
                TotalSum = total,
                AddressId = addressId,
                OrderItems = orderItems
            };

            // Отправляем заказ на API
            var orderResponse = await _httpClient.PostAsJsonAsync("api/Orders", orderDto);

            if (!orderResponse.IsSuccessStatusCode)
            {
                var errorContent = await orderResponse.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = $"Ошибка при создании заказа: {orderResponse.StatusCode} - {errorContent}";
                return RedirectToAction("Cart", "Basket");
            }

            // --- Очистка корзины одним запросом через API ---
            var clearCartResponse = await _httpClient.DeleteAsync($"/api/CartItems/User/{user.IdUser}");
            if (!clearCartResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Заказ создан, но не удалось очистить корзину.";
                return RedirectToAction("Cart", "Basket");
            }

            TempData["SuccessMessage"] = "Заказ успешно оформлен!";
            return RedirectToAction("Cart", "Basket"); // остаёмся на странице корзины
        }


        public async Task<IActionResult> List(string? search, DateTime? startDate, DateTime? endDate)
        {
            var userLogin = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(userLogin))
                return RedirectToAction("Autorization", "Account");

            var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userLogin}");
            if (!userResponse.IsSuccessStatusCode)
                return RedirectToAction("Autorization", "Account");

            var user = await userResponse.Content.ReadFromJsonAsync<User>();
            if (user == null)
                return RedirectToAction("Autorization", "Account");

            var url = $"/api/Orders/User/{user.IdUser}/filter";

            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(search))
                queryParams.Add($"productName={search}");
            if (startDate.HasValue)
                queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue)
                queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");

            if (queryParams.Any())
                url += "?" + string.Join("&", queryParams);

            var ordersResponse = await _httpClient.GetAsync(url);
            if (!ordersResponse.IsSuccessStatusCode)
                return View(new List<Order>());

            var orders = await ordersResponse.Content.ReadFromJsonAsync<List<Order>>();
            return View(orders ?? new List<Order>());
        }


        public async Task<IActionResult> Details(int id)
        {
            // Получаем заказ
            var orderResponse = await _httpClient.GetAsync($"/api/Orders/{id}");
            if (!orderResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Заказ не найден";
                return RedirectToAction("List");
            }

            var order = await orderResponse.Content.ReadFromJsonAsync<Order>();
            if (order == null)
            {
                TempData["ErrorMessage"] = "Заказ не найден";
                return RedirectToAction("List");
            }

            // Получаем информацию о том, на какие товары уже оставлены отзывы
            var userLogin = User.FindFirstValue(ClaimTypes.Name);
            if (!string.IsNullOrEmpty(userLogin))
            {
                var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userLogin}");
                if (userResponse.IsSuccessStatusCode)
                {
                    var user = await userResponse.Content.ReadFromJsonAsync<User>();
                    if (user != null)
                    {
                        // Получаем отзывы пользователя через API
                        var reviewsResponse = await _httpClient.GetAsync($"/api/Reviews/User/{user.IdUser}");
                        if (reviewsResponse.IsSuccessStatusCode)
                        {
                            var userReviews = await reviewsResponse.Content.ReadFromJsonAsync<List<Review>>();
                            var reviewedProductIds = userReviews?.Select(r => r.ProductId).ToList() ?? new List<int>();
                            ViewBag.ReviewedProductIds = reviewedProductIds;
                        }
                    }
                }
            }

            return View(order);
        }
    }
}
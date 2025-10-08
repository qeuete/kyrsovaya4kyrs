using Microsoft.AspNetCore.Mvc;
using Magaz.Models;
using System.Security.Claims;

namespace Magaz.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly HttpClient _httpClient;

        public FavoritesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        // Отображение списка избранного
        public async Task<IActionResult> Favorite()
        {
            try
            {
                var userLogin = User.FindFirstValue(ClaimTypes.Name);
                if (string.IsNullOrEmpty(userLogin))
                    return RedirectToAction("Autorization", "Account");

                var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userLogin}");
                if (!userResponse.IsSuccessStatusCode)
                    return RedirectToAction("Autorization", "Account");

                var user = await userResponse.Content.ReadFromJsonAsync<User>();

                var response = await _httpClient.GetAsync($"/api/FavoriteItems/User/{user.IdUser}");
                if (!response.IsSuccessStatusCode)
                    return View(new List<FavoriteItem>());

                var favorites = await response.Content.ReadFromJsonAsync<List<FavoriteItem>>();
                return View(favorites);
            }
            catch
            {
                TempData["ErrorMessage"] = "Произошла ошибка при загрузке избранного";
                return View(new List<FavoriteItem>());
            }
        }

        // Добавление в избранное
        [HttpPost]
        public async Task<IActionResult> AddToFavorites(int productId, decimal price)
        {
            try
            {
                var userEmail = User.FindFirstValue(ClaimTypes.Name);
                if (string.IsNullOrEmpty(userEmail))
                    return RedirectToAction("Autorization", "Account");

                var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userEmail}");
                if (!userResponse.IsSuccessStatusCode)
                    return RedirectToAction("Autorization", "Account");

                var user = await userResponse.Content.ReadFromJsonAsync<User>();
                if (user == null)
                    return RedirectToAction("Autorization", "Account");

                var favoriteItem = new FavoriteItem
                {
                    UserId = user.IdUser,
                    ProductId = productId,
                    Price = price
                };

                var response = await _httpClient.PostAsJsonAsync("/api/FavoriteItems/AddToFavorites", favoriteItem);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = error.Contains("уже в избранном") ?
                        "Товар уже в избранном" : "Ошибка при добавлении в избранное";
                }
                else
                {
                    TempData["SuccessMessage"] = "Товар добавлен в избранное";
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "Произошла ошибка при добавлении";
            }

            return RedirectToAction("DetailsProduct", "Catalog", new { id = productId });
        }

        // Удаление из избранного
        [HttpPost]
        public async Task<IActionResult> RemoveFromFavorites(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/FavoriteItems/RemoveFromFavorites/{id}");
                if (!response.IsSuccessStatusCode)
                    TempData["ErrorMessage"] = "Ошибка при удалении из избранного";
                else
                    TempData["SuccessMessage"] = "Товар удален из избранного";
            }
            catch
            {
                TempData["ErrorMessage"] = "Произошла ошибка при удалении";
            }

            return RedirectToAction("Favorite");
        }
    }
}

using Magaz.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Magaz.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ReviewsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("Api");
        }

        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            try
            {
                // Получаем все отзывы через API
                var response = await _httpClient.GetAsync("api/Reviews");
                if (response.IsSuccessStatusCode)
                {
                    var reviews = await response.Content.ReadFromJsonAsync<List<Review>>();
                    return View(reviews ?? new List<Review>());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reviews: {ex.Message}");
            }

            return View(new List<Review>());
        }

        // GET: Reviews/ReviewsList?productId=1
        public async Task<IActionResult> ReviewsList(int productId)
        {
            try
            {
                // Получаем отзывы через API
                var response = await _httpClient.GetAsync($"api/Reviews/product/{productId}");

                if (response.IsSuccessStatusCode)
                {
                    var reviews = await response.Content.ReadFromJsonAsync<List<Review>>();

                    // Получаем информацию о товаре через API
                    var productResponse = await _httpClient.GetAsync($"/api/Products/{productId}");
                    if (productResponse.IsSuccessStatusCode)
                    {
                        ViewBag.Product = await productResponse.Content.ReadFromJsonAsync<Product>();
                    }

                    ViewBag.ProductId = productId;

                    // Проверяем, может ли текущий пользователь оставить отзыв
                    if (User.Identity.IsAuthenticated)
                    {
                        var userLogin = User.FindFirstValue(ClaimTypes.Name);
                        if (!string.IsNullOrEmpty(userLogin))
                        {
                            // Получаем пользователя по email
                            var userResponse = await _httpClient.GetAsync($"/api/users/by-email/{userLogin}");
                            if (userResponse.IsSuccessStatusCode)
                            {
                                var user = await userResponse.Content.ReadFromJsonAsync<User>();
                                if (user != null)
                                {
                                    var canReviewResponse = await _httpClient.GetAsync($"api/Reviews/CanReview/{user.IdUser}/{productId}");

                                    if (canReviewResponse.IsSuccessStatusCode)
                                    {
                                        var canReview = await canReviewResponse.Content.ReadFromJsonAsync<bool>();
                                        ViewBag.CanReview = canReview;
                                        ViewBag.UserId = user.IdUser;
                                    }
                                }
                            }
                        }
                    }

                    return View(reviews ?? new List<Review>());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reviews: {ex.Message}");
            }

            ViewBag.ProductId = productId;
            return View(new List<Review>());
        }

        // POST: Reviews/Create
        // POST: Reviews/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int ProductId, int UserId, int Rating, string Comment)
        {
            try
            {
                // Используем DTO вместо полной модели Review
                var reviewDto = new
                {
                    UserId = UserId,
                    ProductId = ProductId,
                    Rating = Rating,
                    Comment = Comment
                };

                var response = await _httpClient.PostAsJsonAsync($"api/Reviews/WithVerification", reviewDto);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Отзыв успешно добавлен!";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();

                    try
                    {
                        var errorObject = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(errorContent);
                        if (errorObject.TryGetProperty("message", out var messageProperty))
                        {
                            TempData["ErrorMessage"] = messageProperty.GetString();
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Не удалось добавить отзыв. Произошла неизвестная ошибка.";
                        }
                    }
                    catch
                    {
                        TempData["ErrorMessage"] = "Не удалось добавить отзыв. " +
                            (response.StatusCode == System.Net.HttpStatusCode.BadRequest ?
                             "Возможно, вы уже оставляли отзыв или не покупали этот товар." :
                             "Произошла ошибка.");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Произошла ошибка при добавлении отзыва: " + ex.Message;
            }

            return RedirectToAction("ReviewsList", new { productId = ProductId });
        }


        // Вспомогательный метод для получения списка товаров с отзывами пользователя
        private async Task SetReviewedProductIds(int userId)
        {
            try
            {
                var reviewsResponse = await _httpClient.GetAsync($"/api/Reviews/User/{userId}");
                if (reviewsResponse.IsSuccessStatusCode)
                {
                    var userReviews = await reviewsResponse.Content.ReadFromJsonAsync<List<Review>>();
                    var reviewedProductIds = userReviews?.Select(r => r.ProductId).ToList() ?? new List<int>();
                    ViewBag.ReviewedProductIds = reviewedProductIds;
                }
                else
                {
                    ViewBag.ReviewedProductIds = new List<int>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading reviewed products: {ex.Message}");
                ViewBag.ReviewedProductIds = new List<int>();
            }
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Reviews/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var review = await response.Content.ReadFromJsonAsync<Review>();
                    if (review != null)
                    {
                        return View(review);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading review for edit: {ex.Message}");
            }

            TempData["ErrorMessage"] = "Отзыв не найден";
            return RedirectToAction(nameof(Index));
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Review review)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/Reviews/{id}", review);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Отзыв успешно обновлен!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Ошибка при обновлении отзыва";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при обновлении отзыва: {ex.Message}";
            }

            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Reviews/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var review = await response.Content.ReadFromJsonAsync<Review>();
                    if (review != null)
                    {
                        return View(review);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading review for delete: {ex.Message}");
            }

            TempData["ErrorMessage"] = "Отзыв не найден";
            return RedirectToAction(nameof(Index));
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Reviews/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Отзыв успешно удален!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Ошибка при удалении отзыва";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при удалении отзыва: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
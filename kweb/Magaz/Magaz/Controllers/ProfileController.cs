using Magaz.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public class ProfileController : Controller
{
    private readonly HttpClient _httpClient;

    public ProfileController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

    // Профиль пользователя
    public async Task<IActionResult> Profile()
    {
        var userId = GetUserId();
        var response = await _httpClient.GetAsync($"/api/users/{userId}");
        response.EnsureSuccessStatusCode();
        var user = await response.Content.ReadFromJsonAsync<User>();

        // Получаем адреса пользователя
        var addrResponse = await _httpClient.GetAsync("/api/useraddresses");
        addrResponse.EnsureSuccessStatusCode();
        var allAddresses = await addrResponse.Content.ReadFromJsonAsync<List<UserAddress>>();
        var userAddresses = allAddresses?.Where(a => a.UserId == userId && !a.Deleted).ToList();

        // гарантируем, что не null
        ViewBag.Addresses = userAddresses ?? new List<UserAddress>();

        return View("~/Views/Account/Profile.cshtml", user);


    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(User model, string? Password)
    {
        var dto = new UpdateUserDto
        {
            Name = model.Name,
            Surname = model.Surname,
            MiddleName = model.MiddleName,
            Email = model.Email,
            Password = Password
        };

        var userId = GetUserId();
        var putResponse = await _httpClient.PutAsJsonAsync($"/api/users/{userId}", dto);
        if (!putResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Ошибка при обновлении профиля");
            return RedirectToAction("Profile");
        }

        return RedirectToAction("Profile");
    }

    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> AddAddress(UserAddressDto model)
    {
        model.UserId = GetUserId();
        var postResponse = await _httpClient.PostAsJsonAsync("/api/useraddresses", model);
        if (!postResponse.IsSuccessStatusCode)
            ModelState.AddModelError("", "Ошибка при добавлении адреса");

        return RedirectToAction("Profile");
    }


    [HttpPost]
    public async Task<IActionResult> EditAddress(UserAddress model)
    {
        var putResponse = await _httpClient.PutAsJsonAsync($"/api/useraddresses/{model.IdAddress}", model);
        if (!putResponse.IsSuccessStatusCode)
            ModelState.AddModelError("", "Ошибка при редактировании адреса");

        return RedirectToAction("Profile");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var deleteResponse = await _httpClient.DeleteAsync($"/api/useraddresses/{id}");
        if (!deleteResponse.IsSuccessStatusCode)
            ModelState.AddModelError("", "Ошибка при удалении адреса");

        return RedirectToAction("Profile");
    }
    [HttpGet]
    public async Task<JsonResult> GetUserAddresses()
    {
        var userId = GetUserId();
        var response = await _httpClient.GetAsync($"/api/useraddresses");
        if (!response.IsSuccessStatusCode)
            return Json(new List<object>());

        var addresses = await response.Content.ReadFromJsonAsync<List<UserAddress>>();
        var userAddresses = addresses?.Where(a => a.UserId == userId && !a.Deleted).ToList();

        return Json(userAddresses ?? new List<UserAddress>());
    }

    [HttpPost]
    public async Task<JsonResult> AddAddressAjax([FromBody] UserAddressDto model)
    {
        model.UserId = GetUserId();
        var response = await _httpClient.PostAsJsonAsync("/api/useraddresses", model);

        if (!response.IsSuccessStatusCode)
            return Json(new { success = false });

        var created = await response.Content.ReadFromJsonAsync<UserAddress>();
        return Json(new { success = true, addressId = created.IdAddress });
    }

    public class UserAddressDto
    {
        public int IdAddress { get; set; } // Для редактирования, 0 если новый
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string House { get; set; } = null!;
        public string? Apartament { get; set; }
        public string? CourierComment { get; set; }
        public int UserId { get; set; } // Обязательный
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

}

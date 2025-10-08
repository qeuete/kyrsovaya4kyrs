using Magaz.Models;

public class UserApiService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<User>> GetUsersAsync()
    {
        var client = _httpClientFactory.CreateClient("Api");
        var users = await client.GetFromJsonAsync<List<User>>("api/Users");
        return users ?? new List<User>();
    }

    public async Task<User?> GetUserAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        return await client.GetFromJsonAsync<User>($"api/Users/{id}");
    }

    public async Task<User?> CreateUserAsync(User user)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PostAsJsonAsync("api/Users", user);

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<User>();
    }


    public async Task<bool> UpdateUserAsync(int id, User user)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PutAsJsonAsync($"api/Users/{id}", user);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.DeleteAsync($"api/Users/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<Role>> GetRolesAsync()
    {
        var client = _httpClientFactory.CreateClient("Api");
        var roles = await client.GetFromJsonAsync<List<Role>>("api/Roles");
        return roles ?? new List<Role>();
    }

}

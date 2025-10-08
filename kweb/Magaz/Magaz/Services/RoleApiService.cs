using Magaz.Models;

public class RoleApiService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RoleApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<Role>> GetRolesAsync()
    {
        var client = _httpClientFactory.CreateClient("Api");
        var roles = await client.GetFromJsonAsync<List<Role>>("api/Roles");
        return roles ?? new List<Role>();
    }

    public async Task<Role?> GetRoleAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        return await client.GetFromJsonAsync<Role>($"api/Roles/{id}");
    }

    public async Task<bool> CreateRoleAsync(Role role)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PostAsJsonAsync("api/Roles", role);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoleAsync(int id, Role role)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PutAsJsonAsync($"api/Roles/{id}", role);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoleAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.DeleteAsync($"api/Roles/{id}");
        return response.IsSuccessStatusCode;
    }
}

using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Magaz.Models;

public class CategoryApiService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CategoryApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        var client = _httpClientFactory.CreateClient("Api");
        var categories = await client.GetFromJsonAsync<List<Category>>("api/Categories");
        return categories ?? new List<Category>();
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        return await client.GetFromJsonAsync<Category>($"api/Categories/{id}");
    }

    public async Task<bool> CreateCategoryAsync(Category category)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PostAsJsonAsync("api/Categories", category);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateCategoryAsync(int id, Category category)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PutAsJsonAsync($"api/Categories/{id}", category);
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.DeleteAsync($"api/Categories/{id}");
        if (response.IsSuccessStatusCode)
            return (true, null);

        var errorContent = await response.Content.ReadAsStringAsync();
        return (false, errorContent);
    }

}

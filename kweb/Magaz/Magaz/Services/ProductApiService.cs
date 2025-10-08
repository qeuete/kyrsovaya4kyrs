using Magaz.Models;
using System.Net.Http.Json;

public class ProductApiService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ProductApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateClient() => _httpClientFactory.CreateClient("Api");

    // === БАЗОВЫЙ ПРОДУКТ ===
    public async Task<int> CreateBaseProductAsync(Product product)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/Products", product);

        if (response.IsSuccessStatusCode)
        {
            var created = await response.Content.ReadFromJsonAsync<Product>();
            return created?.IdProduct ?? 0;
        }

        return 0;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        var client = CreateClient();
        return await client.GetFromJsonAsync<List<Product>>("api/Products") ?? new List<Product>();
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        var client = CreateClient();
        return await client.GetFromJsonAsync<Product>($"api/Products/{id}");
    }

    public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
    {
        var products = await GetProductsAsync();
        return products.Where(p => p.CategoryId == categoryId).ToList();
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var client = CreateClient();
        var response = await client.DeleteAsync($"api/Products/{id}");
        return response.IsSuccessStatusCode;
    }

    // === LAPTOP ===
    public async Task<bool> CreateLaptopAsync(Laptop laptop)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/Laptops", laptop);
        return response.IsSuccessStatusCode;
    }

    // === COMPUTER ===
    public async Task<bool> CreateComputerAsync(Computer computer)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/Computers", computer);
        return response.IsSuccessStatusCode;
    }

    // === PHONE ===
    public async Task<bool> CreatePhoneAsync(Phone phone)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/Phones", phone);
        return response.IsSuccessStatusCode;
    }

    // === TABLET ===
    public async Task<bool> CreateTabletAsync(Tablet tablet)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/Tablets", tablet);
        return response.IsSuccessStatusCode;
    }

    // === TV ===
    public async Task<bool> CreateTvAsync(Tv tv)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/TVs", tv);
        return response.IsSuccessStatusCode;
    }

    // === AUDIO DEVICE ===
    public async Task<bool> CreateAudioDeviceAsync(AudioDevice audio)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/AudioDevices", audio);
        return response.IsSuccessStatusCode;
    }
}

using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Magaz.Models;

public class CartService
{
    private readonly HttpClient _http;

    public CartService(HttpClient http)
    {
        _http = http;
    }

    public async Task AddToCartAsync(int productId, int quantity = 1)
    {
        var cartItem = new
        {
            ProductId = productId,
            Quantity = quantity
        };

        await _http.PostAsJsonAsync("/api/CartItem", cartItem);
    }
}


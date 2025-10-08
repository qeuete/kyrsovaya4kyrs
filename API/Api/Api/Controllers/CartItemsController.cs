using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public CartItemsController(TehnicalShopContext context)
        {
            _context = context;
        }

        [HttpGet("User/{userId}")]
        public async Task<ActionResult<IEnumerable<CartItemDto>>> GetUserCartItems(int userId)
        {
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .Select(ci => new CartItemDto
                {
                    IdCartItem = ci.IdCartItem,
                    Quantity = ci.Quantity,
                    UserId = ci.UserId ?? 0, // Обработка null значения
                    ProductId = ci.ProductId ?? 0, // Обработка null значения
                    Price = ci.Price,
                    Product = ci.Product != null ? new ProductDto
                    {
                        IdProduct = ci.Product.IdProduct,
                        Name = ci.Product.Name ?? string.Empty,
                        ProductUrl = ci.Product.ProductUrl,
                        Brand = ci.Product.Brand,
                        Price = ci.Product.Price
                    } : null
                })
                .ToListAsync();

            return Ok(cartItems);
        }

        [HttpPost("AddToCart")]
        public async Task<ActionResult<CartItem>> AddToCart([FromBody] AddToCartRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                return NotFound("Товар не найден");
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == request.UserId && ci.ProductId == request.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += request.Quantity;
                existingCartItem.Price = product.Price;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = request.UserId,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    Price = product.Price
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("UpdateQuantity/{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateQuantityRequest request)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound();
            }

            if (request.Quantity <= 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = request.Quantity;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("RemoveFromCart/{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound();
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("Total/{userId}")]
        public async Task<ActionResult<decimal>> GetCartTotal(int userId)
        {
            var total = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId)
                .SumAsync(ci => ci.Product.Price * ci.Quantity);
            return total;
        }

        [HttpDelete("User/{userId}")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var items = await _context.CartItems.Where(ci => ci.UserId == userId).ToListAsync();
            if (!items.Any())
                return NotFound();

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }


    public class AddToCartRequest
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateQuantityRequest
    {
        public int Quantity { get; set; }
    }

    // DTO модели в API проекте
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
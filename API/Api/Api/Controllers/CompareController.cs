using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Magaz.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompareController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public CompareController(TehnicalShopContext context)
        {
            _context = context;
        }

        // GET: api/compare?id1=1&id2=2
        [HttpGet]
        public async Task<IActionResult> Get(int id1, int id2)
        {
            var product1 = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.IdProduct == id1);

            var product2 = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.IdProduct == id2);

            if (product1 == null || product2 == null)
            {
                return NotFound(new { message = "Один или оба товара не найдены" });
            }

            // ✅ Проверка категории
            if (product1.CategoryId != product2.CategoryId)
            {
                return BadRequest(new { message = "Сравнивать можно только товары одной категории" });
            }

            var result = new
            {
                Product1 = new
                {
                    product1.IdProduct,
                    product1.Name,
                    product1.Description,
                    product1.Price,
                    product1.Brand,
                    product1.ProductUrl,
                    Category = product1.Category?.NameCategory
                },
                Product2 = new
                {
                    product2.IdProduct,
                    product2.Name,
                    product2.Description,
                    product2.Price,
                    product2.Brand,
                    product2.ProductUrl,
                    Category = product2.Category?.NameCategory
                }
            };

            return Ok(result);
        }

    }
}

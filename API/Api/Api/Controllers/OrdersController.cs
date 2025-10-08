using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public OrdersController(TehnicalShopContext context)
        {
            _context = context;
        }

        // --- Все заказы (для админа) ---
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }

        // --- Один заказ по Id ---
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.IdOrder == id);

            if (order == null)
                return NotFound();

            return order;
        }

        // --- Заказы конкретного пользователя ---
        [HttpGet("User/{userId}")]
        public async Task<ActionResult<IEnumerable<Order>>> GetUserOrders(int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.Date)
                .ToListAsync();
        }

        // --- Создание заказа ---
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder([FromBody] OrderDto orderDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Создаем заказ
                var newOrder = new Order
                {
                    UserId = orderDto.UserId,
                    Date = DateTime.Now,
                    TotalSum = orderDto.TotalSum,
                    OrderItems = new List<OrderItem>()
                };

                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();

                // Добавляем товары
                foreach (var item in orderDto.OrderItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = newOrder.IdOrder,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _context.OrderItems.Add(orderItem);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Подгружаем товары для ответа
                await _context.Entry(newOrder)
                    .Collection(o => o.OrderItems)
                    .Query()
                    .Include(oi => oi.Product)
                    .LoadAsync();

                return CreatedAtAction(nameof(GetOrder), new { id = newOrder.IdOrder }, newOrder);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { error = ex.Message });
            }
        }


        // --- Обновление заказа (например, статус) ---
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.IdOrder)
                return BadRequest();

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Orders.Any(o => o.IdOrder == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // --- Удаление заказа ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // --- Заказы конкретного пользователя с поиском по товару и фильтрацией по дате ---
        [HttpGet("User/{userId}/filter")]
        public async Task<ActionResult<IEnumerable<Order>>> GetUserOrdersFiltered(
            int userId,
            [FromQuery] string? productName,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId);

            if (startDate.HasValue)
                query = query.Where(o => o.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.Date <= endDate.Value);

            if (!string.IsNullOrEmpty(productName))
                query = query.Where(o => o.OrderItems.Any(oi =>
                    oi.Product.Name.Contains(productName)));

            var result = await query
                .OrderByDescending(o => o.Date)
                .ToListAsync();

            return result;
        }


        public class OrderItemDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        public class OrderDto
        {
            public int UserId { get; set; }
            public decimal TotalSum { get; set; }
            public List<OrderItemDto> OrderItems { get; set; } = new();
        }
    }

}


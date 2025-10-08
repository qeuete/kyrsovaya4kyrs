using Magaz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Magaz.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly TehnicalShopContext _context;

        public AnalyticsController(TehnicalShopContext context)
        {
            _context = context;
        }

        public IActionResult Report(DateTime? start, DateTime? end)
        {
            var periodStart = start ?? DateTime.Now.AddMonths(-1);
            var periodEnd = end ?? DateTime.Now;

            var orders = _context.Orders
                .Where(o => o.Date >= periodStart && o.Date <= periodEnd)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product) // подгружаем продукты
                .ToList();

            var totalOrders = orders.Count;
            var totalRevenue = orders.Sum(o => o.TotalSum);
            var totalProductsSold = orders.SelectMany(o => o.OrderItems).Sum(oi => oi.Quantity);

            var topProducts = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.ProductId)
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key ?? 0,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Price * x.Quantity),
                    ProductName = g.First().Product != null ? g.First().Product.Name : "Неизвестный товар"
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList();

            var model = new AnalyticsReportViewModel
            {
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalProductsSold = totalProductsSold,
                TopProducts = topProducts
            };

            return View(model);
        }
    }
}

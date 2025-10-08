using System;
using System.Collections.Generic;

namespace Magaz.Models
{
    public class SalesReportViewModel
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalProductsSold { get; set; }

        // Топ товаров в формате "Название товара - Количество"
        public Dictionary<string, int> TopSellingProducts { get; set; } = new();

        // Для визуализации графиков (по дням)
        public List<DateTime> Dates { get; set; } = new();
        public List<decimal> RevenuePerDay { get; set; } = new();
        public List<int> OrdersPerDay { get; set; } = new();
    }
}

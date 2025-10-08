namespace Magaz.Models
{
    public class AnalyticsReportViewModel
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalProductsSold { get; set; }
        public List<TopProductDto> TopProducts { get; set; } = new();
    }
}

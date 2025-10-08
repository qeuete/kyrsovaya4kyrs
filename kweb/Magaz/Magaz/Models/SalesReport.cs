using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class SalesReport
{
    public int IdReport { get; set; }

    public int UserId { get; set; }

    public DateTime? ReportDate { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public int TotalOrders { get; set; }

    public decimal TotalRevenue { get; set; }

    public int TotalProductsSold { get; set; }

    public string? TopSellingProducts { get; set; }

    public virtual User User { get; set; } = null!;
}

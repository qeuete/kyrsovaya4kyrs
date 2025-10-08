using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Phone
{
    public int IdPhone { get; set; }

    public string ScreenSize { get; set; } = null!;

    public string ScreenType { get; set; } = null!;

    public string Os { get; set; } = null!;

    public string OsVersion { get; set; } = null!;

    public string Storage { get; set; } = null!;

    public decimal Length { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public decimal Weight { get; set; }

    public string ChargingInterface { get; set; } = null!;

    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = null!;
}

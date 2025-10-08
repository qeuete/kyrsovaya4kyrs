using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Tv
{
    public int IdTv { get; set; }

    public decimal ScreenSize { get; set; }

    public string ScreenType { get; set; } = null!;

    public string ScreenResolution { get; set; } = null!;

    public string SmartTv { get; set; } = null!;

    public int Ports { get; set; }

    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Computer
{
    public int IdComputer { get; set; }

    public string Gpu { get; set; } = null!;

    public string Cpu { get; set; } = null!;

    public int Ram { get; set; }

    public string Storage { get; set; } = null!;

    public string Motherboard { get; set; } = null!;

    public string Os { get; set; } = null!;

    public decimal Length { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = null!;
}

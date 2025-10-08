using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Size
{
    public int IdSize { get; set; }

    public string SizeValue { get; set; } = null!;

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

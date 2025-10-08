using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Product
{
    public int IdProduct { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? ProductUrl { get; set; }

    public bool? IsMain { get; set; }

    public string? Brand { get; set; }

    public decimal Price { get; set; }

    public bool IsFavorite { get; set; }

    public int CartQuantity { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<AudioDevice> AudioDevices { get; set; } = new List<AudioDevice>();

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Computer> Computers { get; set; } = new List<Computer>();

    public virtual ICollection<FavoriteItem> FavoriteItems { get; set; } = new List<FavoriteItem>();

    public virtual ICollection<Laptop> Laptops { get; set; } = new List<Laptop>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Phone> Phones { get; set; } = new List<Phone>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Tablet> Tablets { get; set; } = new List<Tablet>();

    public virtual ICollection<Tv> Tvs { get; set; } = new List<Tv>();
}

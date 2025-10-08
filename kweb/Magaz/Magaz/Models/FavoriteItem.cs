using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class FavoriteItem
{
    public int IdFavoriteItem { get; set; }

    public int? UserId { get; set; }

    public int? ProductId { get; set; }

    public decimal Price { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User? User { get; set; }
}

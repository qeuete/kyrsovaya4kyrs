using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class Article
{
    public int IdArticle { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string Content { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Category
{
    public decimal CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Product
{
    public decimal ProductId { get; set; }

    public decimal CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsPlant { get; set; }

    public bool? IsFeatured { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category? Category { get; set; }
    public virtual Inventory? Inventory { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual PlantDetail? PlantDetail { get; set; }

    public virtual ICollection<ProductSpec> ProductSpecs { get; set; } = new List<ProductSpec>();
}

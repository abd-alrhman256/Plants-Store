using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class CartItem
{
    public decimal CartItemId { get; set; }

    public decimal CartId { get; set; }

    public decimal ProductId { get; set; }

    public decimal Quantity { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}

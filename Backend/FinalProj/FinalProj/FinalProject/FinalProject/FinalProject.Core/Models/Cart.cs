using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Cart
{
    public decimal CartId { get; set; }

    public decimal CustomerId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Customer Customer { get; set; } = null!;
}

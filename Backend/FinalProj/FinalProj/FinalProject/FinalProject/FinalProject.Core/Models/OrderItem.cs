using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class OrderItem
{
    public decimal OrderItemId { get; set; }

    public decimal OrderId { get; set; }

    public decimal ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}

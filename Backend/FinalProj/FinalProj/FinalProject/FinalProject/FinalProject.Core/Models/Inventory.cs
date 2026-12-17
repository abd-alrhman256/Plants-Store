using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Inventory
{
    public decimal InventoryId { get; set; }

    public decimal ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal ReorderLevel { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}

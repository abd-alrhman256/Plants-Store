using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class ProductSpec
{
    public decimal SpecId { get; set; }

    public decimal ProductId { get; set; }

    public string SpecName { get; set; } = null!;

    public string SpecValue { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace FinalProject.Core.Models;

public partial class Order
{
    public decimal OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string DeliveryAddress { get; set; } = null!;

    public string? PaymentMethod { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

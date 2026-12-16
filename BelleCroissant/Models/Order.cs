using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public int BranchId { get; set; }

    public DateTime OrderedAt { get; set; }

    public decimal Total { get; set; }

    public decimal DiscountApplied { get; set; }

    public decimal FinalTotal { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

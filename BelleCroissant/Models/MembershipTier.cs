using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class MembershipTier
{
    public int TierId { get; set; }

    public string Name { get; set; } = null!;

    public decimal MonthlyFee { get; set; }

    public int MaxBranches { get; set; }

    public decimal DiscountPercent { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}

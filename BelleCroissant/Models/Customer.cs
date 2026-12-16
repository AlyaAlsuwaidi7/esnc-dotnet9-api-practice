using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int TierId { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual MembershipTier Tier { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class Branch
{
    public int BranchId { get; set; }

    public string Name { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Address { get; set; } = null!;

    public virtual ICollection<BranchMenu> BranchMenus { get; set; } = new List<BranchMenu>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

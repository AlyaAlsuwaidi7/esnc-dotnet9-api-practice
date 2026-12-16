using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class BranchMenu
{
    public int BranchId { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual MenuItem Item { get; set; } = null!;
}

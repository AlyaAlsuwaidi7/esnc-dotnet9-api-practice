using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class MenuItem
{
    public int ItemId { get; set; }

    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    public decimal Price { get; set; }

    public int? Calories { get; set; }

    public bool IsAvailable { get; set; }

    public virtual ICollection<BranchMenu> BranchMenus { get; set; } = new List<BranchMenu>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}

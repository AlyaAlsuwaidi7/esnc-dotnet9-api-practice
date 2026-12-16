using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int ItemId { get; set; }

    public int CustomerId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual MenuItem Item { get; set; } = null!;
}

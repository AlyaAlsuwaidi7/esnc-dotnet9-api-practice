using System;
using System.Collections.Generic;

namespace BelleCroissant.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public int PaymentTypeId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual PaymentType PaymentType { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace WebApiCity.Models;

public partial class City
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Country { get; set; }

    public int? Population { get; set; }

    public bool? IsCapital { get; set; }
}

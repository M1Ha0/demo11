using System;
using System.Collections.Generic;

namespace demo11.Models;

public partial class Addre
{
    public int Idardes { get; set; }

    public string Ardes { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

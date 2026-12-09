using System;
using System.Collections.Generic;

namespace demo11.Models;

public partial class Product
{
    public string Articl { get; set; } = null!;

    public string Productname { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public double Price { get; set; }

    public string Manufacture { get; set; } = null!;

    public string Category { get; set; } = null!;

    public int Sale { get; set; }

    public int? Quantity { get; set; }

    public string Decription { get; set; } = null!;

    public string? Img { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

using System;
using System.Collections.Generic;

namespace demo11.Models;

public partial class Usertable
{
    public string Login { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string Fio { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

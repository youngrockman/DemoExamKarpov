using System;
using System.Collections.Generic;

namespace DemoExamKarpov.Models;

public partial class User
{
    public int UserId { get; set; }

    public int? RoleId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Inn { get; set; }

    public string? Addres { get; set; }

    public string? Phone { get; set; }

    public bool? Salesman { get; set; }

    public bool? Buyer { get; set; }

    public bool? Blocked { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? Role { get; set; }
}

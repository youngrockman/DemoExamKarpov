using System;
using System.Collections.Generic;

namespace DemoExamKarpov.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public int? UserId { get; set; }

    public int? ManufacturerId { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<Orderproduct> Orderproducts { get; set; } = new List<Orderproduct>();

    public virtual User? User { get; set; }
}

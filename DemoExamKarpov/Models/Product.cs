using System;
using System.Collections.Generic;

namespace DemoExamKarpov.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int? ManufacturerId { get; set; }

    public string? ProductName { get; set; }

    public string? ProductCode { get; set; }

    public string? ProductUnit { get; set; }

    public decimal? Price { get; set; }

    public DateOnly? ProductionDay { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<Orderproduct> Orderproducts { get; set; } = new List<Orderproduct>();

    public virtual ICollection<Productmaterial> Productmaterials { get; set; } = new List<Productmaterial>();
}

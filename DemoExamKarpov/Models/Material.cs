using System;
using System.Collections.Generic;

namespace DemoExamKarpov.Models;

public partial class Material
{
    public int MaterialId { get; set; }

    public string? MaterialName { get; set; }

    public decimal? MaterialCount { get; set; }

    public string? MaterialUnit { get; set; }

    public string? MaterialCode { get; set; }

    public decimal? MaterialPrice { get; set; }

    public virtual ICollection<Productmaterial> Productmaterials { get; set; } = new List<Productmaterial>();
}

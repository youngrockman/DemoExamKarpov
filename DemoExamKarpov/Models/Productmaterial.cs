using System;
using System.Collections.Generic;

namespace DemoExamKarpov.Models;

public partial class Productmaterial
{
    public int ProductMateralId { get; set; }

    public int? ProductId { get; set; }

    public int? MaterialId { get; set; }

    public virtual Material? Material { get; set; }

    public virtual Product? Product { get; set; }
}

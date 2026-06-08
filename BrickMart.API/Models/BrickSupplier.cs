using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class BrickSupplier
{
    public int BrickSupplierId { get; set; }

    public int BrickId { get; set; }

    public int SupplierId { get; set; }

    public decimal? SupplyPrice { get; set; }

    public DateOnly? SupplyDate { get; set; }

    public virtual Brick Brick { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}

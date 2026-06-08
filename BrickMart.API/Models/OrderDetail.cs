using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class OrderDetail
{
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int BrickId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public virtual Brick Brick { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}

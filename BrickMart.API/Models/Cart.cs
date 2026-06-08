using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public int BrickId { get; set; }

    public int Quantity { get; set; }

    public virtual Brick Brick { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

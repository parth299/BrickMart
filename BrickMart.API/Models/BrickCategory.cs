using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class BrickCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Brick> Bricks { get; set; } = new List<Brick>();
}

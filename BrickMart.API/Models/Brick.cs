using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class Brick
{
    public int BrickId { get; set; }

    public string BrickName { get; set; } = null!;

    public int CategoryId { get; set; }

    public string? Size { get; set; }

    public string? MaterialType { get; set; }

    public decimal PricePerPiece { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<BrickSupplier> BrickSuppliers { get; set; } = new List<BrickSupplier>();

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual BrickCategory Category { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

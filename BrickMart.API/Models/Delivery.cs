using System;
using System.Collections.Generic;

namespace BrickMart.API.Models;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public int OrderId { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string? DeliveryStatus { get; set; }

    public string? DeliveryPartner { get; set; }

    public string? TrackingNumber { get; set; }

    public virtual Order Order { get; set; } = null!;
}

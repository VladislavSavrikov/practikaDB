using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Tripbooking
{
    public int BookingId { get; set; }

    public int TripId { get; set; }

    public string BookingType { get; set; } = null!;

    public string Details { get; set; } = null!;

    public decimal? Cost { get; set; }

    public DateOnly BookingDate { get; set; }

    public virtual Trip Trip { get; set; } = null!;
}

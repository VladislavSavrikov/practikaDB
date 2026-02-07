using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Trip
{
    public int TripId { get; set; }

    public int TeamId { get; set; }

    public string TripType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Destination { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual Team Team { get; set; } = null!;

    public virtual ICollection<Tripbooking> Tripbookings { get; set; } = new List<Tripbooking>();
}

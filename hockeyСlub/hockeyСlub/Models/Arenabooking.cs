using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Arenabooking
{
    public int BookingId { get; set; }

    public int ArenaId { get; set; }

    public string EventType { get; set; } = null!;

    public DateTime StartDatetime { get; set; }

    public DateTime EndDatetime { get; set; }

    public int BookerId { get; set; }

    public string? Notes { get; set; }

    public virtual Arena Arena { get; set; } = null!;

    public virtual Staff Booker { get; set; } = null!;
}

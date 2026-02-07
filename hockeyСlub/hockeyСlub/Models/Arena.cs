using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Arena
{
    public int ArenaId { get; set; }

    public int ClubId { get; set; }

    public string Name { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int Capacity { get; set; }

    public string? IceCondition { get; set; }

    public virtual ICollection<Arenabooking> Arenabookings { get; set; } = new List<Arenabooking>();

    public virtual Club Club { get; set; } = null!;
}

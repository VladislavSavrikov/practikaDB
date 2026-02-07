using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Sponsorobligationsstatus
{
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Sponsorobligation> Sponsorobligations { get; set; } = new List<Sponsorobligation>();
}

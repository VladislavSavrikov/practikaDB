using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Matchrostersstatus
{
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Matchroster> Matchrosters { get; set; } = new List<Matchroster>();
}

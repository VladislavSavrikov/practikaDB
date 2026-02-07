using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Matchroster
{
    public int RosterId { get; set; }

    public int MatchId { get; set; }

    public int TeamId { get; set; }

    public DateOnly SubmitDate { get; set; }

    public int StatusId { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual ICollection<Rosterplayer> Rosterplayers { get; set; } = new List<Rosterplayer>();

    public virtual Matchrostersstatus Status { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;
}

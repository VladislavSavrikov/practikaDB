using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Playerstatistic
{
    public int StatId { get; set; }

    public int PlayerId { get; set; }

    public int MatchId { get; set; }

    public int Goals { get; set; }

    public int Assists { get; set; }

    public int PenaltyMinutes { get; set; }

    public int? PlusMinus { get; set; }

    public int? Shots { get; set; }

    public int? Hits { get; set; }

    public int? Blocks { get; set; }

    public TimeOnly? TimeOnIce { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;
}

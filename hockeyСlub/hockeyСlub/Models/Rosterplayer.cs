using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Rosterplayer
{
    public int RosterId { get; set; }

    public int PlayerId { get; set; }

    public bool IsCaptain { get; set; }

    public virtual Player Player { get; set; } = null!;

    public virtual Matchroster Roster { get; set; } = null!;
}

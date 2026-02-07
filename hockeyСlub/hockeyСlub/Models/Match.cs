using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Match
{
    public int MatchId { get; set; }

    public int HomeTeamId { get; set; }

    public int AwayTeamId { get; set; }

    public DateOnly MatchDate { get; set; }

    public TimeOnly MatchTime { get; set; }

    public string MatchType { get; set; } = null!;

    public bool IsInternal { get; set; }

    public string? Result { get; set; }

    public string? Score { get; set; }

    public virtual Team AwayTeam { get; set; } = null!;

    public virtual Team HomeTeam { get; set; } = null!;

    public virtual ICollection<Matchroster> Matchrosters { get; set; } = new List<Matchroster>();

    public virtual ICollection<Playerstatistic> Playerstatistics { get; set; } = new List<Playerstatistic>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}

using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Team
{
    public int TeamId { get; set; }

    public int ClubId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsMain { get; set; }

    public virtual Club Club { get; set; } = null!;

    public virtual ICollection<Inventoryitem> Inventoryitems { get; set; } = new List<Inventoryitem>();

    public virtual ICollection<Match> MatchAwayTeams { get; set; } = new List<Match>();

    public virtual ICollection<Match> MatchHomeTeams { get; set; } = new List<Match>();

    public virtual ICollection<Matchroster> Matchrosters { get; set; } = new List<Matchroster>();

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();

    public virtual ICollection<Training> Training { get; set; } = new List<Training>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}

using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Club
{
    public int ClubId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsInternal { get; set; }

    public virtual ICollection<Arena> Arenas { get; set; } = new List<Arena>();

    public virtual ICollection<Merchproduct> Merchproducts { get; set; } = new List<Merchproduct>();

    public virtual ICollection<Otherfinancialtransaction> Otherfinancialtransactions { get; set; } = new List<Otherfinancialtransaction>();

    public virtual ICollection<Playerhistory> Playerhistories { get; set; } = new List<Playerhistory>();

    public virtual ICollection<Sponsorcontract> Sponsorcontracts { get; set; } = new List<Sponsorcontract>();

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();

    public virtual ICollection<Transfer> TransferFromClubs { get; set; } = new List<Transfer>();

    public virtual ICollection<Transfer> TransferToClubs { get; set; } = new List<Transfer>();
}

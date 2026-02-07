using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Player
{
    public int PlayerId { get; set; }

    public int PersonId { get; set; }

    public int TeamId { get; set; }

    public string Position { get; set; } = null!;

    public int JerseyNumber { get; set; }

    public decimal Height { get; set; }

    public decimal Weight { get; set; }

    public string CurrentStatus { get; set; } = null!;

    public decimal? TransferValue { get; set; }

    public virtual ICollection<Medicalrecord> Medicalrecords { get; set; } = new List<Medicalrecord>();

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<Playerhistory> Playerhistories { get; set; } = new List<Playerhistory>();

    public virtual ICollection<Playerstatistic> Playerstatistics { get; set; } = new List<Playerstatistic>();

    public virtual ICollection<Rosterplayer> Rosterplayers { get; set; } = new List<Rosterplayer>();

    public virtual Team Team { get; set; } = null!;

    public virtual ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();

    public virtual ICollection<Training> Training { get; set; } = new List<Training>();
}
